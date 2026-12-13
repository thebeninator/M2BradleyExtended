using System.Linq;
using GHPC;
using GHPC.Audio;
using GHPC.Effects;
using GHPC.PhysicsHelpers;
using GHPC.Player;
using GHPC.Utility;
using GHPC.Weapons;
using UnityEngine;

namespace M2BradleyExtended
{
    internal class OTAManager : MonoBehaviour
    {
        public int WeaponIdx { get; set; }
        public int AmmoCachedIdx { get; set; }

        private float cd = 0f;
        private WeaponSystem weapon = null;
        private PlayerInput player_manager;
        private int self_id;

        void Start()
        {
            weapon = GetComponent<WeaponsManager>().Weapons[WeaponIdx].Weapon;
            weapon.Fired += OnFired;
            self_id = gameObject.GetInstanceID();
        }

        private void OnFired(AmmoType ammo, LiveRound live_round)
        {
            if (ammo.CachedIndex != AmmoCachedIdx) return;

            live_round.gameObject.AddComponent<OverflyTopAttack>();
        }
    }

    [DefaultExecutionOrder(-999)]
    internal class OverflyTopAttack : MonoBehaviour
    {
        private LiveRound live_round;
        private bool detonated = false;

        private void TryDetonate(Collider collider)
        {
            if (detonated) return;
            if (collider.name.ToLower().Contains("cannon")) return;
            if (live_round.TimeTraveled * live_round.Info.MuzzleVelocity < live_round.Info.ArmingDistance) return;

            IArmor maybe_armour = collider?.gameObject?.GetComponent<IArmor>();
            IUnit target = maybe_armour?.Unit; 

            if (maybe_armour == null || target == null) return;

            // snap projectile to point on projectile path that is closest
            // to the (average) centre of the vehicle
            // this is in case we end up overshooting/undershooting the ideal target
            // due to simulation error, and to avoid any manual timing nonsense
            Transform[] transforms = target.transform.Find("transforms").GetComponentsInChildren<Transform>();

            Vector3 top = transforms.Where(t => t.name.Contains("top"))
                .First().position;

            Vector3 centre = transforms.Where(t => t.name.Contains("center"))
                .First().position;

            Vector3 coll_centre = collider.bounds.center;
            Vector3 proj_heading = transform.forward.normalized;

            float step = Vector3.Dot
            (
                (top + centre + coll_centre) / 3f - transform.position, 
                proj_heading
            );

            Vector3 closest_point = transform.position + proj_heading * step;
            transform.position = closest_point;

            live_round._frameData = new GHPC.Weapons.ShotInfo.ShotFrameData(
                vehicleStruck: target, null, armorStruck: maybe_armour, null, null, 
                false, false, hitSomething: true, false, false, false
            );

            live_round.ShotInfo.AddShotFrame(
                closest_point,
                proj_heading,
                live_round._frameData,
                closest_point,
                live_round.transform.parent
            );

            live_round.ShotInfo.Distance = Vector3.Distance(closest_point, live_round.Shooter.transform.position);
            live_round._impactObject = collider.gameObject;
            live_round._framePos = closest_point;
            live_round._frameDir = transform.forward;
            live_round._impactNormal = transform.forward;

            for (int i = -1; i <= 1; i += 2)
            {
                GHPC.Weapons.LiveRound efp;
                efp = LiveRoundMarshaller.Instance.GetRoundOfVisualType(LiveRoundMarshaller.LiveRoundVisualType.Spall)
                    .GetComponent<GHPC.Weapons.LiveRound>();
                efp.Info = Ammo.tow2b_efp_ammo;
                efp.CurrentSpeed = 1200f + i * 15f;
                efp.MaxSpeed = 1200f;
                efp.IsSpall = false;
                efp.Shooter = live_round.Shooter;
                efp.transform.position = closest_point + proj_heading * i * 0.08f;
                efp.transform.forward = Vector3.down;
                efp.Init(null, target);
            }

            ParticleEffectsManager.Instance.CreateImpactEffectOfType(live_round.Info,
                ParticleEffectsManager.FusedStatus.Fuzed, ParticleEffectsManager.SurfaceMaterial.None, false, transform.position);

            ImpactSFXManager.Instance.PlaySimpleImpactAudio(ImpactAudioType.Missile, transform.position);

            live_round.Detonate();

            detonated = true;
        }

        void Awake()
        {
            live_round = GetComponent<LiveRound>();
        }

        void OnDisable()
        {
            Component.Destroy(this);
        }

        void Update()
        {
            RaycastHit hit;

            RuntimeDebug.DrawLine(transform.position, transform.position + Vector3.down * 2.35f);
            RuntimeDebug.RenderDebug(Camera.main);

            Ray ray = new Ray(transform.position, Vector3.down);
            if (
                RaycastColliderUtils.Raycast(ray, out hit, 2.35f, ConstantsAndInfoManager.Instance.LaserRangefinderLayerMask)
                && hit.collider.CompareTag("Penetrable")
            )
            {
                TryDetonate(hit.collider);
                return;
            }
        }
    }
}

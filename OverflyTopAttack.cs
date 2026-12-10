using GHPC;
using GHPC.PhysicsHelpers;
using GHPC.Player;
using GHPC.Utility;
using GHPC.Weapons;
using MelonLoader;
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

        private void Detonate(Collider collider)
        {
            if (detonated) return;
            if (collider.name.ToLower().Contains("cannon")) return;
            if (live_round.TimeTraveled * live_round.Info.MuzzleVelocity < live_round.Info.ArmingDistance) return;

            MelonLogger.Msg(collider.name);

            // snap projectile to point on projectile path that is closest
            // to the centre of the collider
            // this is in case we end up overshooting/undershooting the target
            // due to simulation error, and to avoid any manual timing nonsense
            Vector3 centre = collider.bounds.center;
            Vector3 proj_heading = transform.forward.normalized;
            float step = Vector3.Dot(centre - transform.position, proj_heading);

            Vector3 closest_point = transform.position + proj_heading * step;

            transform.position = closest_point;

            live_round._frameData = new GHPC.Weapons.ShotInfo.ShotFrameData(
                null, null, null, null, null, 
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
            live_round.Detonate();

            GHPC.Weapons.LiveRound efp;
            efp = LiveRoundMarshaller.Instance.GetRoundOfVisualType(LiveRoundMarshaller.LiveRoundVisualType.HEAT)
                .GetComponent<GHPC.Weapons.LiveRound>();
            efp.Info = Ammo.m919_round_codex.AmmoType;
            efp.CurrentSpeed = 1400f;
            efp.MaxSpeed = 1400f;
            efp.IsSpall = false;
            efp.Shooter = live_round.Shooter;
            efp.transform.position = closest_point;
            efp.transform.forward = Vector3.down;
            efp.Init(null, null);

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

            RuntimeDebug.DrawLine(transform.position, transform.position + Vector3.down * 10f);
            RuntimeDebug.RenderDebug(Camera.main);

            Ray ray = new Ray(transform.position, Vector3.down);
            if (
                RaycastColliderUtils.Raycast(ray, out hit, 5f, ConstantsAndInfoManager.Instance.LaserRangefinderLayerMask)
                && hit.collider.CompareTag("Penetrable")
            )
            {
                Detonate(hit.collider);
                return;
            }
        }
    }
}

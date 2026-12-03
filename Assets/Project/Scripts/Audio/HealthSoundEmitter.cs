
using ProjectFantasy.Combat;
using ProjectFantasy.Core;
using ProjectFantasy.Weapon;
using UnityEngine;
namespace ProjectFantasy.Audio
{
    // 체력 이벤트에 맞춰 피격·막기·가드 파괴·사망음 재생 (플레이어·적·허수아비 공용)
    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public sealed class HealthSoundEmitter : MonoBehaviour
    {
        private const int NoFrame = -1;
        private int guardBrokenFrame = NoFrame;
        [SerializeField] private SoundPlayer soundPlayer;
        [SerializeField] private SoundData hitSound;
        [SerializeField] private SoundData heavyHitSound;
        [SerializeField] private SoundData blockSound;
        [SerializeField] private SoundData guardBreakSound;
        [SerializeField] private SoundData deathSound;
        [SerializeField] private SoundData rejectedSound;
        [SerializeField] private SoundData armoredHitSound;

        private Health health;
        private ShieldGuard shieldGuard;
        private IHealthFloor healthFloor;
        private void Awake()
        {
            health = GetComponent<Health>();
            TryGetComponent(out shieldGuard);
            if (soundPlayer == null) soundPlayer = FindFirstObjectByType<SoundPlayer>();
            TryGetComponent(out healthFloor);
        }
        private void OnEnable()
        {
            health.Damaged += HandleDamaged;
            health.Blocked += HandleBlocked;
            health.Died += HandleDied;
            health.Rejected += HandleRejected;
            if (shieldGuard != null) shieldGuard.GuardBroken += HandleGuardBroken;
        }
        private void OnDisable()
        {
            health.Damaged -= HandleDamaged;
            health.Blocked -= HandleBlocked;
            health.Died -= HandleDied;
            health.Rejected -= HandleRejected;
            if (shieldGuard != null) shieldGuard.GuardBroken -= HandleGuardBroken;
        }
        // 물리만 재생 (마법은 투사체 명중음이 담당), 양손검이면 무거운 타격음
        private void HandleDamaged(DamageInfo damageInfo)
        {
            if (Time.frameCount == guardBrokenFrame) return;
            if (damageInfo.Type != DamageType.Physical) return;
            if (armoredHitSound != null && healthFloor != null && healthFloor.IsActive)
            {
                soundPlayer.Play(armoredHitSound, damageInfo.HitPoint);
                return;
            }
            bool isHeavy = heavyHitSound != null && damageInfo.IsFromWeapon(WeaponType.TwoHanded);
            soundPlayer.Play(isHeavy ? heavyHitSound : hitSound, damageInfo.HitPoint);
        }
        private void HandleBlocked(DamageInfo damageInfo) => soundPlayer.Play(blockSound, damageInfo.HitPoint);
        private void HandleGuardBroken(DamageInfo damageInfo)
        {
            guardBrokenFrame = Time.frameCount;
            soundPlayer.Play(guardBreakSound, damageInfo.HitPoint);
        }
        private void HandleDied() => soundPlayer.Play(deathSound, transform.position);
        private void HandleRejected(DamageInfo damageInfo) => soundPlayer.Play(rejectedSound, damageInfo.HitPoint);
    }
}

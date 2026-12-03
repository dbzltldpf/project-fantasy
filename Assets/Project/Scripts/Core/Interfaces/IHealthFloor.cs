using UnityEngine;
namespace ProjectFantasy.Core
{
    // 체력이 내려갈 수 있는 하한 제공 (보스 갑옷 등)
    public interface IHealthFloor
    {
        bool IsActive { get; }
        int GetMinHealth(int maxHealth);
    }
}

/// <summary>
/// SessionData와 SaveData 필드 간의 동기화를 자동화하기 위한 어트리뷰트입니다.
/// </summary>
using System;

[AttributeUsage(AttributeTargets.Field)]
public class DataSyncAttribute : Attribute
{
    public string TargetFieldName;      // 매핑할 SaveData의 변수명
    public bool AccumulateOnSave;       // 저장 시 기존 값에 누적(+=)할지, 덮어쓸지(=) 여부 (int 자료형 전용)
    public bool LoadToSession;          // 게임 로드/시작 시 SaveData에서 SessionData로 값을 복사해올지 여부

    public DataSyncAttribute(string targetFieldName, bool accumulateOnSave = false, bool loadToSession = false)
    {
        TargetFieldName = targetFieldName;
        AccumulateOnSave = accumulateOnSave;
        LoadToSession = loadToSession;
    }
}

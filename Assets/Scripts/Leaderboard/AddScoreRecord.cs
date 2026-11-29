using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddScoreRecord : MonoBehaviour
{
    [SerializeField] private Transform Records;
    [SerializeField] public GameObject RecordPrefab;

    private List<SetRecordDetails> recordsList = new List<SetRecordDetails>();

    public void AddRecord(string name, int score)
    {
        SetRecordDetails record = Instantiate(RecordPrefab, Records).GetComponent<SetRecordDetails>();
        record.SetName(name);
        record.SetScore(score);
        recordsList.Add(record);
    }

    public void ClearRecords()
    {
        for (int i = 0; i < recordsList.Count; i++)
        {
            Destroy(recordsList[i].gameObject);
        }
        recordsList.Clear();
    }
}

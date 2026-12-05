using CustomUtility;
using UnityEngine;

public class TestMinMax : MonoBehaviour
{
    [SerializeField] [MinMax(-3f, 3f)] private Vector2 minMax = new Vector2(1f, 2f);
    [SerializeField] [MinMax(5f, 10f)] private Vector2Int maxMax = new Vector2Int(1, 2);
    
}
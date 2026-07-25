using UnityEngine;

public class KeepBGM : MonoBehaviour
{
    void Awake()
    {
        // ⭐️【修正版】自分と同じ「BGMManager」という名前の箱が、すでに存在しているかチェック！
        GameObject[] objs = GameObject.FindGameObjectsWithTag("BGM");

        if (objs.Length > 1)
        {
            // すでに別のBGMが流れているなら、自分は消滅する！
            Destroy(this.gameObject);
        }
        else
        {
            // 自分以外にいないなら、永遠に消えない魔法をかける！
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
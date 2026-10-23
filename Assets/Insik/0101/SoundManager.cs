using System;
using System.Collections.Generic;
using UnityEngine;

public enum Bgm {Bgm}
public enum Sfx {Jump, Magnet}
public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("AudioClip")]
    [SerializeField] private AudioClip[] BgmClip;
    [SerializeField] private AudioClip[] SfxClip;

    [Header("AudioSourse")]
    [SerializeField] private AudioSource BgmSourse;
    [SerializeField] private AudioSource SfxSourse;

    private Dictionary<Bgm, AudioClip> BgmDic;
    private Dictionary<Sfx, AudioClip> SfxDic;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitDictionary();

    }

    private void InitDictionary()
    {
        BgmDic = new Dictionary<Bgm, AudioClip>();
        SfxDic = new Dictionary<Sfx, AudioClip>();

        for(int i = 0; i < BgmClip.Length; ++i)
        {
            BgmDic[(Bgm)i] = BgmClip[i];
        }
        for(int i = 0; i < SfxClip.Length; ++i)
        {
            SfxDic[(Sfx)i] = SfxClip[i];
        }
    }

    public void PlayBgm(Bgm BgmType)
    {
        if(BgmDic.TryGetValue(BgmType, out var clip))
        {
            BgmSourse.clip = clip;
            BgmSourse.loop = true;
            BgmSourse.Play();
        }
        else
        {
            Debug.Log("없어요 ㅋ");
        }
    }

    public void PlaySfx(Sfx SfxType)
    {
        if(SfxDic.TryGetValue(SfxType, out var clip))
        {
            SfxSourse.PlayOneShot(clip);
        }
        else
        {
            Debug.Log("없어요 ㅋ");
        }
    }
}

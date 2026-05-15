using System.Collections;
using Spine.Unity;
using UnityEngine;

public class CombatantVFXController : MonoBehaviour
{
    public string vfxRootName = "VFX";
    public string buffObjectName = "BUFF";
    public string debuffObjectName = "DEBUFF";
    public float fallbackDuration = 1f;

    private GameObject buffObject;
    private GameObject debuffObject;
    private Coroutine buffRoutine;
    private Coroutine debuffRoutine;

    private void Awake()
    {
        CacheVFXObjects();
        HideAll();
    }

    public void PlayBuff()
    {
        CacheVFXObjects();
        PlayOnce(buffObject, ref buffRoutine);
    }

    public void PlayDebuff()
    {
        CacheVFXObjects();
        PlayOnce(debuffObject, ref debuffRoutine);
    }

    public void HideAll()
    {
        SetActive(buffObject, false);
        SetActive(debuffObject, false);
    }

    private void CacheVFXObjects()
    {
        Transform vfxRoot = FindChildRecursive(transform, vfxRootName);
        if (vfxRoot == null)
        {
            return;
        }

        if (buffObject == null)
        {
            Transform buff = FindChildRecursive(vfxRoot, buffObjectName);
            buffObject = buff != null ? buff.gameObject : null;
        }

        if (debuffObject == null)
        {
            Transform debuff = FindChildRecursive(vfxRoot, debuffObjectName);
            debuffObject = debuff != null ? debuff.gameObject : null;
        }
    }

    private void PlayOnce(GameObject effectObject, ref Coroutine routine)
    {
        if (effectObject == null)
        {
            return;
        }

        if (routine != null)
        {
            StopCoroutine(routine);
        }

        routine = StartCoroutine(PlayEffectRoutine(effectObject));
    }

    private IEnumerator PlayEffectRoutine(GameObject effectObject)
    {
        SetActive(effectObject, true);

        float duration = RestartParticleSystems(effectObject);
        duration = Mathf.Max(duration, RestartSpineAnimations(effectObject));
        duration = Mathf.Max(duration, fallbackDuration);

        yield return new WaitForSeconds(duration);

        SetActive(effectObject, false);
    }

    private float RestartParticleSystems(GameObject effectObject)
    {
        float duration = 0f;
        ParticleSystem[] particleSystems = effectObject.GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem particleSystem in particleSystems)
        {
            ParticleSystem.MainModule main = particleSystem.main;
            duration = Mathf.Max(duration, main.duration + main.startLifetime.constantMax);
            particleSystem.Clear(true);
            particleSystem.Play(true);
        }

        return duration;
    }

    private float RestartSpineAnimations(GameObject effectObject)
    {
        float duration = 0f;
        SkeletonAnimation[] skeletonAnimations = effectObject.GetComponentsInChildren<SkeletonAnimation>(true);
        foreach (SkeletonAnimation skeletonAnimation in skeletonAnimations)
        {
            string animationName = skeletonAnimation.AnimationName;
            if (string.IsNullOrEmpty(animationName))
            {
                continue;
            }

            skeletonAnimation.Initialize(false);
            skeletonAnimation.loop = false;
            Spine.TrackEntry entry = skeletonAnimation.AnimationState.SetAnimation(0, animationName, false);
            if (entry != null && entry.Animation != null)
            {
                duration = Mathf.Max(duration, entry.Animation.Duration);
            }
        }

        return duration;
    }

    private void SetActive(GameObject target, bool active)
    {
        if (target != null && target.activeSelf != active)
        {
            target.SetActive(active);
        }
    }

    private Transform FindChildRecursive(Transform parent, string childName)
    {
        if (parent == null || string.IsNullOrEmpty(childName))
        {
            return null;
        }

        foreach (Transform child in parent)
        {
            if (child.name == childName)
            {
                return child;
            }

            Transform found = FindChildRecursive(child, childName);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}

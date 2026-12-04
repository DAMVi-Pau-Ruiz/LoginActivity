
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GiftParticleController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private GameObject firstParticlePrefab;
    [SerializeField] private GameObject secondParticlePrefab;

    [Header("Pool")]
    [SerializeField] private int initialPoolSize = 50;
    [SerializeField] private int maxPoolSize = 200;

    [Header("Movement")]
    [SerializeField] private float minUpDistance = 120f;
    [SerializeField] private float maxUpDistance = 220f;
    [SerializeField] private float minSideDistance = 80f;
    [SerializeField] private float maxSideDistance = 200f;
    [SerializeField] private float upDuration = 0.3f;
    [SerializeField] private float fallDuration = 1f;
    [SerializeField] private float fadeDuration = 0.4f;

    [Header("Rotation")]
    [SerializeField] private float minRotation = 180f;
    [SerializeField] private float maxRotation = 720f;

    private List<GameObject> particlePool = new List<GameObject>();

    private void Awake()
    {
        CreateInitialPool();
    }

    private void CreateInitialPool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateParticle(firstParticlePrefab);
            CreateParticle(secondParticlePrefab);
        }
    }

    private void CreateParticle(GameObject prefab)
    {
        GameObject particle = Instantiate(prefab, canvasRect);

        particle.SetActive(false);

        particlePool.Add(particle);
    }

    public void SpawnParticles(RectTransform origin)
    {
        SpawnParticle(origin, firstParticlePrefab, -1);
        SpawnParticle(origin, secondParticlePrefab, 1);
    }

    private void SpawnParticle(RectTransform origin, GameObject prefab, int direction)
    {
        GameObject particleObject = GetAvailableParticle(prefab);

        if (particleObject == null)
            return;

        particleObject.transform.SetAsFirstSibling();
        particleObject.SetActive(true);

        RectTransform particle = particleObject.GetComponent<RectTransform>();
        Image particleImage = particleObject.GetComponent<Image>();

        particleImage.DOKill();
        particle.DOKill();

        particleImage.color = new Color(
            particleImage.color.r,
            particleImage.color.g,
            particleImage.color.b,
            1f
        );

        particle.position = origin.position;

        float initialRotation = Random.Range(-30f, 30f);
        particle.rotation = Quaternion.Euler(0, 0, initialRotation);

        Vector2 startPosition = particle.anchoredPosition;

        float randomUpDistance = Random.Range(minUpDistance, maxUpDistance);
        float randomSideDistance = Random.Range(minSideDistance, maxSideDistance);
        float randomFallDistance = Random.Range(minSideDistance, maxSideDistance);

        Vector2 upperPosition = startPosition + new Vector2(
            randomSideDistance * direction,
            randomUpDistance
        );

        Vector2 finalPosition = new Vector2(
            upperPosition.x + randomFallDistance * direction,
            -canvasRect.rect.height * 0.65f
        );

        float randomRotation = Random.Range(minRotation, maxRotation);
        int rotationDirection = Random.Range(0, 2) == 0 ? -1 : 1;

        Sequence sequence = DOTween.Sequence();

        sequence.Append(
            particle.DOAnchorPos(upperPosition, upDuration)
                .SetEase(Ease.OutQuad)
        );

        sequence.Append(
            particle.DOAnchorPos(finalPosition, fallDuration)
                .SetEase(Ease.InQuad)
        );

        sequence.Join(
            particle.DORotate(
                new Vector3(0, 0, randomRotation * rotationDirection),
                upDuration + fallDuration
            )
        );

        sequence.Append(
            particleImage.DOFade(0f, fadeDuration)
                .SetEase(Ease.Linear)
        );

        sequence.OnComplete(() =>
        {
            particleObject.SetActive(false);
        });
    }

    private GameObject GetAvailableParticle(GameObject prefab)
    {
        foreach (GameObject particle in particlePool)
        {
            if (!particle.activeInHierarchy && particle.name.StartsWith(prefab.name))
            {
                return particle;
            }
        }

        if (particlePool.Count < maxPoolSize)
        {
            CreateParticle(prefab);

            return particlePool[particlePool.Count - 1];
        }

        return null;
    }

    private void OnDestroy()
    {
        DOTween.KillAll();
    }
}

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectMoveAnimation : MonoBehaviour
{
    [SerializeField] private TypeOfContainer _typeOfObjects;

    [Header("For Clouds")]
    [SerializeField] private GameObject _rightCloud;
    [SerializeField] private GameObject _leftCloud;

    private Renderer _renderer;
    private MaterialPropertyBlock _mpb;
    private Coroutine _animationCoroutine;
    private float _transitionDuration = 0.4f;

    private const float BASE_MATERIAL_ALPHA = 0.15f;
    private const float BASE_FRESNEL_POWER = 5f;
    private const float VORTEX_FRESNEL_POWER = 1f;

    private const string GLASS_MATERIAL_ALPHA_PARAM = "_Alpha";
    private const string GLASS_MATERIAL_VORTEX_BOOL = "_ShowVortex";
    private const string GLASS_MATERIAL_FRESNEL_POWER_PARAM = "_FresnelPower";

    private readonly Vector3 _rightCloudBasePosition = new Vector3(-0.814999998f, -0.138999999f, 0.114f);
    private readonly Vector3 _leftCloudBasePosition = new Vector3(0.141000003f, -0.138999999f, 0.114f);
    private const float CLOUD_MOVE_DISTANCE = -0.885f;

    private const float BOX_SHOW_POSITION = 1.25f;

    private static readonly int AlphaID = Shader.PropertyToID(GLASS_MATERIAL_ALPHA_PARAM);
    private static readonly int VortexID = Shader.PropertyToID(GLASS_MATERIAL_VORTEX_BOOL);
    private static readonly int FresnelID = Shader.PropertyToID(GLASS_MATERIAL_FRESNEL_POWER_PARAM);

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _mpb = new MaterialPropertyBlock();
    }

    private void Start()
    {
        /*if (_typeOfObjects == TypeOfContainer.GlassSphere ||
            _typeOfObjects == TypeOfContainer.GlassBox)
        {*/
            _renderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(AlphaID, BASE_MATERIAL_ALPHA);
            _mpb.SetFloat(FresnelID, BASE_FRESNEL_POWER);
            _mpb.SetFloat(VortexID, 0f);
            _renderer.SetPropertyBlock(_mpb);
        //}
    }

    public void ShowObject(TypeOfContainer container, bool showObject)
    {
        switch (container)
        {
            case TypeOfContainer.GlassSphere:
            case TypeOfContainer.GlassBox:
                ShowVortexObject(showObject);
                break;
            case TypeOfContainer.Carts2D:
                ShowCarts(showObject);
                break;
            case TypeOfContainer.Box:
                PlayOpenBox(showObject);
                break;
            case TypeOfContainer.Clouds:
                ShowCloudMove(showObject);
                break;
        }
    }

    public void ShowVortexObject(bool play)
    {
        float targetAlpha = play ? BASE_MATERIAL_ALPHA : 1f;
        float targetFresnel = play ? BASE_FRESNEL_POWER : VORTEX_FRESNEL_POWER;
        float vortexToggle = play ? 0f : 1f;

        if (_animationCoroutine != null)
        {
            StopCoroutine(_animationCoroutine);
        }

        _animationCoroutine = StartCoroutine(SmoothAnimation(targetAlpha, targetFresnel, vortexToggle));
    }

    public void PlayOpenBox(bool openBox)
    {
        transform.DOKill();

        Vector3 targetPos = openBox
            ? new Vector3(0f, BOX_SHOW_POSITION, 0f)
            : Vector3.zero;

        transform.DOLocalMove(
            targetPos,
            _transitionDuration
        )
        .SetEase(Ease.OutBack);
    }

    public void ShowCarts(bool open)
    {
        transform.DOKill(true);

        float deltaY = open ? -180f : 180f;

        transform.DOLocalRotate(
            Vector3.up * deltaY,
            _transitionDuration
        )
        .SetRelative(true) 
        .SetEase(Ease.InOutCubic);
    }

    public void ShowCloudMove(bool openCloud)
    {
        if (_rightCloud == null || _leftCloud == null)
            return;

        _rightCloud.transform.DOKill();
        _leftCloud.transform.DOKill();

        Vector3 rightTarget = openCloud
            ? _rightCloudBasePosition + Vector3.right * CLOUD_MOVE_DISTANCE
            : _rightCloudBasePosition;

        Vector3 leftTarget = openCloud
            ? _leftCloudBasePosition - Vector3.right * CLOUD_MOVE_DISTANCE
            : _leftCloudBasePosition;

        _rightCloud.transform.DOLocalMove(rightTarget, _transitionDuration)
            .SetEase(Ease.InOutSine);

        _leftCloud.transform.DOLocalMove(leftTarget, _transitionDuration)
            .SetEase(Ease.InOutSine);
    }

    private IEnumerator SmoothAnimation(float targetAlpha, float targetFresnel, float vortexToggle)
    {
        _renderer.GetPropertyBlock(_mpb);

        float startAlpha = _mpb.GetFloat(AlphaID);
        float startFresnel = _mpb.GetFloat(FresnelID);

        if (vortexToggle > 0f)
        {
            _mpb.SetFloat(VortexID, 1f);
        }

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / _transitionDuration;
            float k = Mathf.SmoothStep(0f, 1f, t);

            _mpb.SetFloat(AlphaID, Mathf.Lerp(startAlpha, targetAlpha, k));
            _mpb.SetFloat(FresnelID, Mathf.Lerp(startFresnel, targetFresnel, k));

            _renderer.SetPropertyBlock(_mpb);
            yield return null;
        }

        _mpb.SetFloat(AlphaID, targetAlpha);
        _mpb.SetFloat(FresnelID, targetFresnel);

        if (vortexToggle <= 0f)
        {
            _mpb.SetFloat(VortexID, 0f);
        }

        _renderer.SetPropertyBlock(_mpb);
    }
}

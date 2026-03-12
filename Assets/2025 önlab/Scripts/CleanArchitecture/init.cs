using UnityEngine;

public class AppInit : MonoBehaviour
{
    public static AppInit Instance { get; private set; }

    public IGravityService GravityService { get; private set; }

    public ToggleGravityUsecase ToggleGravityUsecase { get; private set; }

    public GravityPresenter GravityPresenter { get; private set; }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        GravityPresenter = CreateNewPresenter();
    }

    public static GravityPresenter CreateNewPresenter()
    {
        var newService = new GravityService();
        var newUseCase = new ToggleGravityUsecase(newService);
        GameObject presenterObj = new GameObject("GravityPresenter");

        var presenter = presenterObj.AddComponent<GravityPresenter>();
        presenter.SetUseCase(newUseCase);

        return presenter;
    }
}
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;

    public FirebaseAuth auth;
    public FirebaseFirestore db;

    public bool IsReady { get; private set; }

    public bool InitializationFailed { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeFirebase()
    {
        FirebaseApp.CheckAndFixDependenciesAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    InitializationFailed = true;
                    Debug.LogError(
                        "Firebase initialization failed: " + task.Exception
                    );
                    return;
                }

                if (task.Result == DependencyStatus.Available)
                {
                    auth = FirebaseAuth.DefaultInstance;
                    db = FirebaseFirestore.DefaultInstance;

                    IsReady = true;

                    Debug.Log("Firebase connected successfully!");
                }
                else
                {
                    InitializationFailed = true;

                    Debug.LogError(
                        "Firebase dependency error: " + task.Result
                    );
                }
            });
    }
}
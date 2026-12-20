using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;

public class LoginController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject registrationPanel;

    [Header("Login Input Fields")]
    public TMP_InputField loginEmail;
    public TMP_InputField loginPassword;

    [Header("Registration Input Fields")]
    public TMP_InputField registerUsername;
    public TMP_InputField registerEmail;
    public TMP_InputField registerPassword;
    public TMP_InputField confirmPassword;

    [Header("Message Popup")]
    public GameObject messagePanel;
    public TMP_Text messageText;

    private Coroutine messageCoroutine;

    private FirebaseAuth auth;
    private FirebaseFirestore db;

    private void Start()
    {
        ShowLogin();
        messagePanel.SetActive(false);
    }

    // CHECK FIREBASE CONNECTION
    private bool FirebaseReady()
    {
        if (FirebaseManager.Instance == null ||
            !FirebaseManager.Instance.IsReady)
        {
            ShowMessage("Firebase is not ready. Please try again.");
            return false;
        }

        auth = FirebaseManager.Instance.auth;
        db = FirebaseManager.Instance.db;

        return true;
    }

    // SHOW LOGIN PANEL
    public void ShowLogin()
    {
        loginPanel.SetActive(true);
        registrationPanel.SetActive(false);
    }

    // SHOW REGISTRATION PANEL
    public void ShowRegistration()
    {
        loginPanel.SetActive(false);
        registrationPanel.SetActive(true);
    }

    // BACK TO MAIN MENU
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // LOGIN
    public void Login()
    {
        string email = loginEmail.text.Trim();
        string password = loginPassword.text;

        if (string.IsNullOrEmpty(email) &&
            string.IsNullOrEmpty(password))
        {
            ShowMessage("Fields cannot be empty.");
            return;
        }

        if (string.IsNullOrEmpty(email))
        {
            ShowMessage("Please enter your email.");
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowMessage("Please enter your password.");
            return;
        }

        if (!IsValidEmail(email))
        {
            ShowMessage("Please enter a valid email address.");
            return;
        }

        if (!FirebaseReady()) return;

        auth.SignInWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Login Error: " + task.Exception);

                    ShowMessage("Login failed. Check your email and password.");
                    return;
                }

                ShowMessage("Login successful! Welcome back.");

                Debug.Log("Login successful. User ID: " +
                    task.Result.User.UserId);
            });
    }

    // REGISTRATION
    public void Register()
    {
        string username = registerUsername.text.Trim();
        string email = registerEmail.text.Trim();
        string password = registerPassword.text;
        string confirm = confirmPassword.text;

        // ALL FIELDS EMPTY
        if (string.IsNullOrEmpty(username) &&
            string.IsNullOrEmpty(email) &&
            string.IsNullOrEmpty(password) &&
            string.IsNullOrEmpty(confirm))
        {
            ShowMessage("Fields cannot be empty.");
            return;
        }

        // ANY FIELD EMPTY
        if (string.IsNullOrEmpty(username) ||
            string.IsNullOrEmpty(email) ||
            string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(confirm))
        {
            ShowMessage("Please fill in all fields.");
            return;
        }

        // EMAIL VALIDATION
        if (!IsValidEmail(email))
        {
            ShowMessage("Please enter a valid email address.");
            return;
        }

        // PASSWORD LENGTH
        if (password.Length < 6)
        {
            ShowMessage("Password must be at least 6 characters.");
            return;
        }

        // PASSWORD CONFIRMATION
        if (password != confirm)
        {
            ShowMessage("Passwords do not match!");
            return;
        }

        if (!FirebaseReady()) return;

        // CHECK USERNAME AVAILABILITY
        string usernameLower = username.ToLowerInvariant();

        DocumentReference usernameRef =
            db.Collection("usernames").Document(usernameLower);

        usernameRef.GetSnapshotAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Username Check Error: " + task.Exception);
                    ShowMessage("Unable to check username. Please try again.");
                    return;
                }

                if (task.Result.Exists)
                {
                    ShowMessage("Username is not available. Choose another.");
                    return;
                }

                CreateFirebaseAccount(
                    username,
                    usernameLower,
                    email,
                    password,
                    usernameRef
                );
            });
    }

    // CREATE FIREBASE ACCOUNT
    private void CreateFirebaseAccount(
        string username,
        string usernameLower,
        string email,
        string password,
        DocumentReference usernameRef)
    {
        auth.CreateUserWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    string error = task.Exception?.ToString() ?? "";
                    string lowerError = error.ToLowerInvariant();

                     Debug.LogError("Registration Error: " + error);

                     if (lowerError.Contains("emailalreadyinuse") ||
                     lowerError.Contains("email-already-in-use") ||
                     lowerError.Contains("email exists"))
                     {
                    ShowMessage("Email is already in use. Please log in.");
                     }
                    else if (lowerError.Contains("weakpassword"))
                    {
                    ShowMessage("Password must be stronger.");
                    }
                    else if (lowerError.Contains("invalidemail"))
                    {
                    ShowMessage("Please enter a valid email.");
                    }
                    else
                    {
                    ShowMessage("Registration failed. Please try again.");
                    }

                    
                    return;
                }

                FirebaseUser user = task.Result.User;

                SaveUserProfile(
                    user,
                    username,
                    usernameLower,
                    email,
                    usernameRef
                );
            });
    }

    // SAVE USER PROFILE TO FIRESTORE
    private void SaveUserProfile(
        FirebaseUser user,
        string username,
        string usernameLower,
        string email,
        DocumentReference usernameRef)
    {
        DocumentReference userRef =
            db.Collection("users").Document(user.UserId);

        Dictionary<string, object> userData =
            new Dictionary<string, object>
            {
                { "username", username },
                { "email", email },
                { "createdAt", Timestamp.GetCurrentTimestamp() }
            };

        Dictionary<string, object> usernameData =
            new Dictionary<string, object>
            {
                { "uid", user.UserId }
            };

        WriteBatch batch = db.StartBatch();

        batch.Set(userRef, userData);
        batch.Set(usernameRef, usernameData);

        batch.CommitAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Firestore Save Error: " + task.Exception);

                    ShowMessage("Account created, but profile saving failed.");
                    return;
                }

                Debug.Log("Registration and Firestore profile saved!");

                ShowMessage(
                    "Registration successful! Welcome to The Last Message."
                );
            });
    }

    // EMAIL FORMAT VALIDATION
    private bool IsValidEmail(string email)
    {
        try
        {
            var address = new System.Net.Mail.MailAddress(email);
            return address.Address == email;
        }
        catch
        {
            return false;
        }
    }

    // DISPLAY MESSAGE
    public void ShowMessage(string message)
    {
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageText.text = message;
        messagePanel.SetActive(true);

        messageCoroutine = StartCoroutine(HideMessage());
    }

    // HIDE MESSAGE AFTER 3 SECONDS
    private IEnumerator HideMessage()
    {
        yield return new WaitForSeconds(3f);

        messagePanel.SetActive(false);
        messageCoroutine = null;
    }
}
using Firebase.Database;
using Firebase;
using UnityEngine;
using Firebase.Extensions;

public class FireBaseDatabaseManager : MonoBehaviour
{
    private DatabaseReference databaseReference;

    private void Awake()
    {
        FirebaseApp app = FirebaseApp.DefaultInstance;
        databaseReference = FirebaseDatabase.DefaultInstance.RootReference;
    }
    public void WriteDatabase(string id, string message)
    {
        databaseReference.Child("Users").Child(id).SetValueAsync(message).ContinueWithOnMainThread(task => {
            if (task.IsCompleted)
            {
                Debug.Log("Success");
            }
            else
            {
                Debug.Log("Failed"+task.Exception);
            }
        });
    }
    public void ReadDatabase(string id)
    {
        databaseReference.Child("Users").Child(id).GetValueAsync().ContinueWithOnMainThread(task => {
            if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                Debug.Log("Read Success:    " + snapshot.Value.ToString());
            }
            else
            {
                Debug.Log("Failed" + task.Exception);
            }
        });
    }
}

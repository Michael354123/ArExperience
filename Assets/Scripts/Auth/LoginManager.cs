using System;
using System.Threading.Tasks;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using ArExperience.Firebase;

namespace ArExperience.Auth
{
    public class LoginManager : MonoBehaviour
    {
        public static LoginManager Instance { get; private set; }

        public event Action OnLoginSuccess;
        public event Action<string> OnLoginError;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        FirebaseAuth Auth => FirebaseManager.Instance.Auth;

        public async Task Login(string email, string password)
        {
            if (!ValidateInputs(email, password)) return;

            try
            {
                await Auth.SignInWithEmailAndPasswordAsync(email, password);
                OnLoginSuccess?.Invoke();
            }
            catch (FirebaseException ex)
            {
                OnLoginError?.Invoke(GetFriendlyError(ex.ErrorCode));
            }
            catch (Exception ex)
            {
                OnLoginError?.Invoke(ex.Message);
            }
        }

        public async Task SendPasswordReset(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                OnLoginError?.Invoke("Ingresa tu correo para recuperar la contraseña.");
                return;
            }
            try
            {
                await Auth.SendPasswordResetEmailAsync(email);
            }
            catch (Exception ex)
            {
                OnLoginError?.Invoke(ex.Message);
            }
        }

        bool ValidateInputs(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                OnLoginError?.Invoke("Correo electrónico inválido.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                OnLoginError?.Invoke("La contraseña no puede estar vacía.");
                return false;
            }
            return true;
        }

        string GetFriendlyError(int code) => code switch
        {
            17011 => "No existe una cuenta con ese correo.",
            17009 => "Contraseña incorrecta.",
            17010 => "Demasiados intentos fallidos. Inténtalo más tarde.",
            _ => "Error de autenticación. Verifica tus datos."
        };
    }
}

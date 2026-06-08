using System;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using ArExperience.Firebase;

namespace ArExperience.Auth
{
    public class RegisterManager : MonoBehaviour
    {
        public static RegisterManager Instance { get; private set; }

        const int MIN_PASSWORD_LENGTH = 6;

        public event Action OnRegisterSuccess;
        public event Action<string> OnRegisterError;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        FirebaseAuth Auth => FirebaseManager.Instance.Auth;

        public async Task Register(string email, string password, string confirmPassword)
        {
            string validationError = Validate(email, password, confirmPassword);
            if (validationError != null)
            {
                OnRegisterError?.Invoke(validationError);
                return;
            }

            try
            {
                await Auth.CreateUserWithEmailAndPasswordAsync(email, password);
                OnRegisterSuccess?.Invoke();
            }
            catch (FirebaseException ex)
            {
                OnRegisterError?.Invoke(GetFriendlyError(ex.ErrorCode));
            }
            catch (Exception ex)
            {
                OnRegisterError?.Invoke(ex.Message);
            }
        }

        string Validate(string email, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                return "Correo electrónico inválido.";
            if (string.IsNullOrWhiteSpace(password) || password.Length < MIN_PASSWORD_LENGTH)
                return $"La contraseña debe tener al menos {MIN_PASSWORD_LENGTH} caracteres.";
            if (password != confirmPassword)
                return "Las contraseñas no coinciden.";
            return null;
        }

        bool IsValidEmail(string email) =>
            Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");

        string GetFriendlyError(int code) => code switch
        {
            17007 => "Ya existe una cuenta con ese correo.",
            17026 => "La contraseña es demasiado débil.",
            _ => "Error al registrar. Inténtalo de nuevo."
        };
    }
}

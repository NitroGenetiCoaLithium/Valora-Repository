using System;
using Microsoft.Data.SqlClient;

namespace Object_Oriented_Programming
{
    public abstract class BaseValidator
    {
        public abstract bool ValidateInputs(string username, string password, out string errorMessage);

        public virtual LoginValidationResult Authenticate(string username, string password)
        {
            if (!ValidateInputs(username, password, out string errorMessage))
            {
                return new LoginValidationResult
                {
                    IsSuccess = false,
                    IsLockedOut = false,
                    Title = "Validation Error",
                    Message = errorMessage
                };
            }

            return new LoginValidationResult
            {
                IsSuccess = true,
                IsLockedOut = false,
                Title = "Success",
                Message = string.Empty
            };
        }
    }

    public sealed class LoginValidationResult
    {
        public bool IsSuccess { get; set; }
        public bool IsLockedOut { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }

    public class LoginPageValidation : BaseValidator
    {
        private readonly string _connectionString;
        private readonly int _maxAttempts;
        private int _failedAttempts;

        public LoginPageValidation(string connectionString, int maxAttempts = 10)
        {
            _connectionString = string.IsNullOrWhiteSpace(connectionString)
                ? throw new ArgumentException("Connection string cannot be empty.", nameof(connectionString))
                : connectionString;
            _maxAttempts = Math.Max(1, maxAttempts);
            _failedAttempts = 0;
        }

        public int FailedAttempts => _failedAttempts;
        public int MaxAttempts => _maxAttempts;
        public bool IsLockedOut => _failedAttempts >= _maxAttempts;

        public override bool ValidateInputs(string username, string password, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Please enter both username and password.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public override LoginValidationResult Authenticate(string username, string password)
        {
            if (IsLockedOut)
            {
                return new LoginValidationResult
                {
                    IsSuccess = false,
                    IsLockedOut = true,
                    Title = "Locked Out",
                    Message = "Access Denied. Maximum attempts reached. Please restart the application."
                };
            }

            if (!ValidateInputs(username, password, out string validationError))
            {
                return new LoginValidationResult
                {
                    IsSuccess = false,
                    IsLockedOut = false,
                    Title = "Validation Error",
                    Message = validationError
                };
            }

            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                string query = "SELECT COUNT(1) FROM tbl_logInfos WHERE user_name = @Username AND pass_word = @Password";

                using SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    _failedAttempts = 0;
                    return new LoginValidationResult
                    {
                        IsSuccess = true,
                        IsLockedOut = false,
                        Title = "Success",
                        Message = string.Empty
                    };
                }

                _failedAttempts++;
                int attemptsLeft = _maxAttempts - _failedAttempts;

                if (_failedAttempts >= _maxAttempts)
                {
                    return new LoginValidationResult
                    {
                        IsSuccess = false,
                        IsLockedOut = true,
                        Title = "Locked Out",
                        Message = $"Maximum {_maxAttempts} failed login attempts reached! Access is permanently locked for this session. Please end the task and restart the application."
                    };
                }

                return new LoginValidationResult
                {
                    IsSuccess = false,
                    IsLockedOut = false,
                    Title = "Login Failed",
                    Message = $"Invalid username or password. You have {attemptsLeft} attempt(s) remaining."
                };
            }
            catch (Exception ex)
            {
                return new LoginValidationResult
                {
                    IsSuccess = false,
                    IsLockedOut = false,
                    Title = "Error",
                    Message = "Database connection error: " + ex.Message
                };
            }
        }
    }
}
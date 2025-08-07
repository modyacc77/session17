using System;

namespace BankApp
{
    class BankAccount
    {
        // Fields
        public const string BankCode = "BNK001";
        public readonly DateTime CreatedDate;

        private int _accountNumber;
        private string _fullName;
        private string _nationalID;
        private string _phoneNumber;
        private string _address;
        private decimal _balance;

        private static int _nextAccountNumber = 1000;

        // Properties
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be null or empty.");
                _fullName = value;
            }
        }

        public string NationalID
        {
            get => _nationalID;
            set
            {
                if (!IsValidNationalID(value))
                    throw new ArgumentException("National ID must be exactly 14 digits.");
                _nationalID = value;
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (!IsValidPhoneNumber(value))
                    throw new ArgumentException("Phone number must start with '01' and be 11 digits.");
                _phoneNumber = value;
            }
        }

        public string Address
        {
            get => _address;
            set => _address = value; // Optional, no validation
        }

        public decimal Balance
        {
            get => _balance;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Balance cannot be negative.");
                _balance = value;
            }
        }

        // Constructors
        public BankAccount()
        {
            _accountNumber = _nextAccountNumber++;
            CreatedDate = DateTime.Now;
            FullName = "Unknown";
            NationalID = "00000000000000";
            PhoneNumber = "01000000000";
            Address = "N/A";
            Balance = 0;
        }

        public BankAccount(string fullName, string nationalID, string phoneNumber, string address, decimal balance)
        {
            _accountNumber = _nextAccountNumber++;
            CreatedDate = DateTime.Now;
            FullName = fullName;
            NationalID = nationalID;
            PhoneNumber = phoneNumber;
            Address = address;
            Balance = balance;
        }

        public BankAccount(string fullName, string nationalID, string phoneNumber, string address)
            : this(fullName, nationalID, phoneNumber, address, 0)
        {
        }

        // Methods
        public void ShowAccountDetails()
        {
            Console.WriteLine("----- Account Details -----");
            Console.WriteLine($"Bank Code     : {BankCode}");
            Console.WriteLine($"Account Number: {_accountNumber}");
            Console.WriteLine($"Full Name     : {FullName}");
            Console.WriteLine($"National ID   : {NationalID}");
            Console.WriteLine($"Phone Number  : {PhoneNumber}");
            Console.WriteLine($"Address       : {Address}");
            Console.WriteLine($"Balance       : {Balance:C}");
            Console.WriteLine($"Created Date  : {CreatedDate}");
            Console.WriteLine("----------------------------\n");
        }

        public bool IsValidNationalID(string id)
        {
            return id != null && id.Length == 14 && long.TryParse(id, out _);
        }

        public bool IsValidPhoneNumber(string phone)
        {
            return phone != null && phone.Length == 11 && phone.StartsWith("01") && long.TryParse(phone, out _);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Using parameterized constructor
                BankAccount account1 = new BankAccount(
                    "Ahmed Ali",
                    "29805011234567",
                    "01012345678",
                    "Cairo, Egypt",
                    1000.50m
                );

                // Using overloaded constructor (balance is 0)
                BankAccount account2 = new BankAccount(
                    "Sara Mohamed",
                    "30102021234567",
                    "01123456789",
                    "Alexandria, Egypt"
                );

                account1.ShowAccountDetails();
                account2.ShowAccountDetails();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}

namespace Homework
{
    internal class CompanyEmployee
    {
        private string _fullName;
        private string _position;
        private string _phone;
        private string _email;
        private double _salary;

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        public string Position
        {
            get { return _position; }
            set { _position = value; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public double Salary
        {
            get { return _salary; }
            set { _salary = value; }
        }

        public CompanyEmployee(string fullName, string position, string phone, string email, double salary)
        {
            _fullName = fullName;
            _position = position;
            _phone = phone;
            _email = email;
            _salary = salary;
        }

        public override string ToString()
        {
            return $"{_fullName} | {_position} | Tel: {_phone} | Email: {_email} | Salary: {_salary}";
        }
    }
}
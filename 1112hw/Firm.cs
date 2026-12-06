using _1112hw;
using System;
using System.Collections.Generic;

namespace Homework
{
    internal class Firm
    {
        private string _name;
        private DateTime _foundedDate;
        private string _businessProfile;
        private string _directorFullName;
        private int _employeesCount;
        private string _address;
        private List<CompanyEmployee> _employees;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public DateTime FoundedDate
        {
            get { return _foundedDate; }
            set { _foundedDate = value; }
        }

        public string BusinessProfile
        {
            get { return _businessProfile; }
            set { _businessProfile = value; }
        }

        public string DirectorFullName
        {
            get { return _directorFullName; }
            set { _directorFullName = value; }
        }

        public int EmployeesCount
        {
            get { return _employeesCount; }
            set { _employeesCount = value; }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        public List<CompanyEmployee> Employees
        {
            get { return _employees; }
            set { _employees = value; }
        }

        public Firm(
            string name,
            DateTime foundedDate,
            string businessProfile,
            string directorFullName,
            int employeesCount,
            string address,
            List<CompanyEmployee> employees)
        {
            _name = name;
            _foundedDate = foundedDate;
            _businessProfile = businessProfile;
            _directorFullName = directorFullName;
            _employeesCount = employeesCount;
            _address = address;
            _employees = employees;
        }

        public override string ToString()
        {
            return $"{_name} ({_businessProfile}), Founded: {_foundedDate:yyyy-MM-dd}, Dir: {_directorFullName}, Emp: {_employeesCount}, Addr: {_address}";
        }
    }
}
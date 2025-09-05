# ATM Management System

A Windows Forms-based **ATM Software** developed using **C# and .NET Framework**, integrated with **MySQL** for secure data handling and transaction management. This system simulates real ATM operations such as balance inquiry, deposit, withdrawal, and more.

---

#  Features

-  Secure login using ATM PIN
-  Check balance
-  Deposit and withdraw money
-  Change ATM PIN
-  View mini statement / transaction history
-  User-friendly GUI using Windows Forms
-  MySQL database integration for persistent data storage

---

#  Tech Stack

| Component       | Technology               |
|----------------|--------------------------|
| Language        | C#                       |
| Framework       | .NET (Windows Forms)     |
| Database        | MySQL                    |
| Tools Used      | Visual Studio, MySQL Workbench, WAMP |
| DB Connector    | MySQL.Data NuGet Package |

---

# Project Structure

ATM-Management-System/
├── Forms/
│ ├── Login.cs
│ ├── Dashboard.cs
│ ├── Withdraw.cs
│ ├── Deposit.cs
│ ├── PinChange.cs
│ └── MiniStatement.cs
├── Program.cs
├── DBConnection.cs
├── atm.sql <-- MySQL database script

--

#  Requirements

- Windows OS
- Visual Studio (Community or above)
- .NET Framework (4.5 or above)
- MySQL Server (XAMPP, WAMP, or standalone)
- MySQL Workbench or phpMyAdmin

---

#  How to Run the Project

 1. Clone or Download
```bash
git clone https://github.com/YourUsername/ATM-Management-System.git

2. Set up Database

Import the atm.sql file into MySQL using phpMyAdmin or MySQL Workbench
Create a database named atmdb (or as defined in your connection string)

3. Configure DB Connection

Open DBConnection.cs
Edit the connection string:
string conn = "server=localhost;user id=root;password=;database=atmdb;";

4. Open in Visual Studio

Open the solution .sln file
Restore NuGet packages (especially MySql.Data)
Build the solution

5. Run the Application

Press F5 or click Start to launch the ATM software

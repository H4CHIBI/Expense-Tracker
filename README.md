💰 Expense Tracker System
A robust and intuitive system designed to help users effectively manage their personal finances. Users can securely log in, set and monitor their budget, and maintain a comprehensive, searchable history of all their financial transactions.

🚀 Key Features
- User Authentication: Secure login and registration system.

- Budget Management: Tools to set, view, and track against a predefined budget.

- Transaction Logging: Easily record and categorize all income and expenses.

- Transaction History: A persistent, searchable record of all financial activity.

- Data Persistence: Uses a reliable MySQL database for all financial records.

🛠️ Technologies Used
Category      Technology       Notes/Requirement
Programming Language       VB.NET (Visual Basic .NET)       Main development language.
Framework                  .NET Framework                   "Required runtime environment (e.g., .NET 4.7 or higher)."
Database                   MySQL                            Requires a running MySQL server instance.
Connector                  MySQL Connector/NET              Required to establish a connection between the app and the database.
IDE                        Microsoft Visual Studio 2022     Recommended environment for development and running.

⚠️ Security Disclaimer
Important Note on Authentication:

This project, in its current state, does not use password hashing (e.g., bcrypt or SHA-256). User passwords are stored in plain text in the MySQL database.

- For Production Use: This implementation is highly insecure and should NOT be used in any production or real-world environment where security is a concern.

- Recommendation: It is strongly recommended that any future development or fork of this project implements secure password hashing (e.g., using a cryptography library) before deployment.

📋 Prerequisites
Before running this project, ensure you have the following:

1. Microsoft Visual Studio (The IDE used for development).

2. A running MySQL Server instance.

3. The MySQL Connector/NET installed on your development machine (and referenced in the project).

⚙️ Setup and Installation
1. Database Configuration
Create a new database in your MySQL server (e.g., named expensetracker_db).

Locate the database script file (e.g., database_schema.sql - you will need to provide this file).

Execute the SQL script to create the necessary tables (Users, Transactions, Budgets, etc.).

2. Application Configuration
   1. Clone this repository to your local machine:
   git clone https://github.com/H4CHIBI/Expense-Tracker

   3. Open the solution file (.sln) in Microsoft Visual Studio 2022.

   4. Update the database connection string in the appropriate configuration file to match your MySQL server details (server address, database name, username, and password).
      
3. Running the Application
   1. Build the solution in Visual Studio (Build > Build Solution).

   2. Run the application (Debug > Start Debugging, or press F5).

🤝 Contributing
Contributions are welcome! If you have suggestions for features or find a bug, please feel free to open an Issue or submit a Pull Request.

📧 Contact
Your Name - vinardo.butil@gmail.com

Project Link: https://github.com/H4CHIBI/Expense-Tracker

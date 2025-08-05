Develop a finance management system in C# that tracks transactions, enforces data integrity,
and supports multiple transaction types and account behaviors. Your solution must integrate
interfaces, records, and sealed classes to achieve modularity, immutability, and inheritance
control.
Define core models using records
a. Create a record type to represent financial data:
Transaction
int Id
DateTime Date
decimal Amount
string Category
Implement Payment Behavior Using Interfaces
b. Define an interface ITransactionProcessor with the following method:
void Process(Transaction transaction)
c. Create three concrete classes implementing this interface:
BankTransferProcessor
MobileMoneyProcessor
CryptoWalletProcessor
Each class must provide a distinct implementation of the Process method, printing a message
that reflects the transaction amount and category.
Create a General Account and Seal a Specialized Account
d. Define a base class Account with the following:
Fields
string AccountNumber (property)
decimal Balance (protected setter)
Constructor
Accepts accountNumber and initialBalance
Methods
virtual void ApplyTransaction(Transaction transaction) — deducts the
amount from the balance
e. Define a sealed class SavingsAccount that:
Inherits from Account
Overrides ApplyTransaction:
If transaction amount is greater than balance, display “Insufficient funds”
Otherwise, apply the deduction and print the updated balance
Integrate and Simulate System in Main Application
f. Create a class FinanceApp with the following responsibilities:
Fields
List<Transaction> \_transactions
Method
Run()
i. Instantiate a SavingsAccount with an account number and initial balance (e.g., 1000)
ii. Create three Transaction records with sample values:
Category examples: “Groceries”, “Utilities”, “Entertainment”
iii. Use the following processors to process each transaction:
MobileMoneyProcessor → Transaction 1
BankTransferProcessor → Transaction 2
CryptoWalletProcessor → Transaction 3
iv. Apply each transaction to the SavingsAccount using ApplyTransaction
v. Add all transactions to \_transactions
Main()
i. Create an instance of FinanceApp and call Run()
QUESTION 2
Design and implement a healthcare system that manages patient


note this is not a console base
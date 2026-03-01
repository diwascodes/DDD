# Thinking in DDD: CoolShop Customer Management

## TDD vs DDD: What's the difference?
In this project, we are using **DDD to design** the system and **TDD to build** it. They are like a Map and a Compass.

### 1. DDD (Domain-Driven Design) - The "Map"
DDD is about **Designing**. It answers: *"What are we building?"*
- **The Focus**: The "Domain" (the real business problem of CoolShop).
- **The Practice**: Talking to stakeholders to find "Leads" vs "Customers".
- **The Code**: Creating the `Customer` entity and `IValidationStrategy` to mirror the professional world.
- **Goal**: To make sure the code makes sense to the business.

### 2. TDD (Test-Driven Development) - The "Compass"
TDD is about **Process**. It answers: *"How do we build it correctly?"*
- **The Focus**: The "Tests".
- **The Practice**: Writing a test (Red), making it pass (Green), and cleaning up (Refactor).
- **The Code**: Your `DomainTests.cs` and `ApplicationTests.cs`.
- **Goal**: To make sure the code works and is safe to change.

### How they work together here:
1. **DDD** told us: "A Lead needs a Phone Number." (That's a business rule).
2. **TDD** led us to write: `Lead_Must_Have_Phone_Test`.
3. If we change the rule in DDD, we update the TDD test first to prove the new rule works.

---

## 1. Project Structure (The DDD Way)
If you usually put logic in the DB or use "data-only" classes, you are likely using one of these patterns:

### 1. The Anemic Domain Model
This is where your C# classes are just "bags of properties" (only getters and setters) with **zero logic**. 
- **The Problem**: The "Behavior" (like validation) is pushed out into Services or the Database. 
- **The Result**: Your code becomes harder to test and maintain as it grows.

### 2. Transaction Script
This is when you write a single procedure (or Method) that handle everything from start to finish.
- **The Approach**: `public void Save(Customer c) { /* 100 lines of validation, SQL, and logging mixed together */ }`
- **When to use**: Great for very simple apps, but leads to "Spaghetti Code" in complex systems.

### 3. The "Smart Database" (Database-Centric)
This is what you mentioned: putting types and validation rules in SQL constraints/triggers.
- **Advantages**: Guarantees data integrity at the lowest level.
- **Disadvantages**: Harder to unit test, hard to version control business logic, and tightly couples you to that specific DB vendor (making migration to EF or NoSQL much harder).

## Code vs Database: The Great Debate
You asked: *"If validation changes, isn't it easier to just change the Database?"* 

It feels easier at first, but here is why DDD (the Code approach) is considered **safer and better** for professional projects:

### 1. Version Control (The "Time Machine")
- **Code**: Changes are tracked in **Git**. You can see WHO changed a rule, WHY they changed it, and REVERT it instantly if it breaks.
- **Database**: If you change a trigger or a constraint in SQL directly, you often lose the history of what was there before.

### 2. Testing (The "Safety Net")
- **Code**: I can run 1,000 validation tests in 1 second on my laptop without even being connected to the internet.
- **Database**: To test a DB rule, you have to write a script, connect to SQL, insert data, and check the error. It's much slower and requires more "setup".

### 3. Complexity (The "IQ" of the System)
- **Database**: SQL is great for simple things (*"Is this null?"*). It is **terrible** for complex things (*"If the BillAmount > 10,000 and the city is Pune, then apply a discount rule and validage the Manager's signature"*).
- **Code**: With the **Strategy Pattern** we implemented, you can write the most complex rules in the world using clean C#, and your database stays "Dumb and Fast".

### 4. The "Open-Closed" Principle
In our DDD code, if a new rule comes for a "Gold Customer," you don't even change the `Customer` class. You just create a **new** `GoldValidationStrategy.cs`. 
*   **The Database way**: You might have to modify an existing table or a complex trigger, which risks breaking everything else.

### Summary
Changing the DB feels like "magic" because it’s live, but DDD gives you **control, safety, and speed**.

## The Deployment Challenge: "But Code Requires a Rebuild!"
You are 100% correct. If a rule is hard-coded in C#, you must:
1. Change code -> 2. Build -> 3. Run Tests -> 4. Deploy to Production.

This takes time. If you use a **Database Rule Table**, you can change it in 1 second. 

### Why we STILL prefer code for core logic:
"Immediate" is a double-edged sword. If you change a rule in the DB "immediately" and it has a typo, you have **broken production immediately**. There was no "Safety Net" (Tests) to catch it. 

### The Hybrid Solution (The DDD Way)
In high-change environments, we don't pick just one. We use a **Data-Driven Strategy**:

1. **The Metadata is in the DB**: For example, you store the `MinimumBillAmount` in a database table.
2. **The Logic is in the Code**: The `CustomerValidationStrategy` reads that value from the DB and checks it.

**Result**: You can change the *Value* immediately in the DB, but the *Rule* (the behavior) stays safe and testable in the code.

#### Example:
- **DB**: `Table: Settings { Key: "MinBill", Value: 500 }`
- **C#**: `if (bill < settings.MinBill) throw new Exception();`

This gives you the **Speed of DB** with the **Safety of DDD**.

## 1. Project Structure (The DDD Way)
To truly "think" in DDD, you should organzie your code so that the **Domain** is at the center, and the **Infrastructure** and **Tests** are on the outside.

### Folder Layout:
- `Domain/`: Core entities (`Customer.cs`) and validation rules. **Zero dependencies**.
- `Application/`: Services (`CustomerService.cs`) that coordinate the domain logic.
- `Data/`: Infrastructure implementation (`AdoNetCustomerRepository.cs`) that handles the database.
- `Tests/`:
    - `Domain/`: Pure unit tests for your rules (fastest).
    - `Application/`: Interaction tests using Moq/Callbacks (the CCTV tests).
    - `Infrastructure/`: Integration tests that talk to a real SQL database.

## 2. Define the Ubiquitous Language (Strategic Design)
In DDD, we start by talking to experts. For CoolShop, we identified:
- **Lead**: A person who visits but doesn't buy.
- **Customer**: A person who completes a transaction (Bill details required).
- **Validation Rule**: A flexible constraint that changes based on context.

## 2. Model the Domain First (Persistence Ignorance)
Don't think about SQL Server or EF yet. Create your Domain objects.
- **The Entity**: `Customer.cs` contains the data and business rules.
- **The Invariant**: A "Lead" cannot exist without a Phone Number. A "Customer" cannot exist without Bill details.
- **The Pattern**: Use the **Strategy Pattern** for validation. This allows adding new rules (Phase 2, 3) without changing the `Customer` class.

## 3. Implement the Memento Pattern for "Cancel/Undo"
The requirement to "revert to original values" is a classic use case for the **Memento Pattern**.
- Before editing, the `Customer` object saves its current state (`SaveState()`).
- If the user clicks "Cancel", the object restores itself (`Revert()`).

## 4. Abstract the Data Layer (Repository Pattern)
To migrate from ADO.NET to EF seamlessly:
- Create `ICustomerRepository`.
- The Application Layer only talks to this interface.
- **Phase 1**: Inject `AdoNetCustomerRepository`.
- **Phase 2**: Create `EfCustomerRepository` and swap the injection. 0 lines of Domain code change.

## 6. Persistence in DDD: The "Save" Logic
In DDD, the Domain is the boss, but it doesn't know how to save itself.

### The Flow:
1. **Application Service**: Receives a `Customer` object.
2. **Domain Layer**: The service calls `customer.Validate()`. If it fails, no DB call happens.
3. **Repository (Infrastructure)**: If valid, the service calls `_repository.Add(customer)`.
4. **Mapping**: The Repository "unpacks" the `Customer` object into SQL parameters (or an EF Entity) and pushes it to the DB.

### Why this way?
- **Zero Business Logic in SQL**: Your stored procedures or SQL strings shouldn't decide if a Lead is valid. That's the Domain's job.
- **Easy Migration**: When you switch to Entity Framework, you only change the **Infrastructure** project. The **Domain** and **Application** projects stay exactly the same.
- **Clean Transactions**: In more complex apps, we use a "Unit of Work" to ensure multiple saves happen in one transaction.

## 7. Testing in DDD: The 3 Layers
We **do** test saving to the database, but we do it in a specific way to keep our tests fast and reliable.

### Layer 1: Domain Unit Tests (Fast & Pure)
- **What**: Test the `Customer` class and `ValidationStrategy`.
- **How**: No Database. No Mocking. Just `new Customer(...)` and `Should.Throw`.
- **Goal**: Ensure the "Invariants" (rules) are always true.

### Layer 2: Application Service Tests (The "CCTV" Test)
- **What**: This is exactly the example you shared! we call this **"Interaction Testing"**.
- **When**: Use this when you want to verify that your **Application Service** (like `CustomerService`) is doing its job of coordinating.
- **Why**: You aren't testing *if* the database can save; you are testing *if* the Service correctly handed the data over to the Repository.

#### How it works:
1. **The Setup**: You use a Mock (like Moq) to pretend to be the `ICustomerRepository`.
2. **The Callback (The CCTV)**: As you said, you set up a "camera" to capture what object is being sent to the `Add()` or `Save()` method.
3. **The Verify**: You make sure the Service didn't forget to call the repository.
4. **The Assert**: You check the "captured" data to ensure the Service didn't accidentally change the Email or Name before sending it to be saved.

**Goal**: To prove that the "glue" between your Domain and Infrastructure is working correctly.

### Layer 3: Infrastructure Integration Tests (The Database)
- **What**: Test the `AdoNetCustomerRepository`.
- **How**: Connect to a **Real Database** (or a local DB).
- **Goal**: This is where you do what you mentioned: **Save a value, read it back, and compare.** 
- **Distinction**: We keep these separate because they are slow and can fail due to network/configuration issues, not just code bugs.

## Where do we use Interfaces in Testing?
Interfaces (`ICustomerRepository`, `IValidationStrategy`) are the secret ingredient that makes DDD testable.

### 1. Application/Interaction Tests (The Interface is ESSENTIAL)
This is where the interface is used the most. Because the `CustomerService` depends on `ICustomerRepository` (the interface), we can:
- **Mock it**: Create a "fake" repository using Moq.
- **Why**: We don't want a real database. We just want to know if the service called the interface correctly.
- **Analogy**: You are testing the **Plug**, not the **Power Plant**.

### 2. Domain Unit Tests (Interface as a Strategy)
We use the `IValidationStrategy` interface here.
- **Why**: It allows us to pass in different rules (`LeadValidation` vs `CustomerValidation`) to the same `Customer` object.
- **Result**: We test if the object behaves correctly based on the interface implementation we give it.

### 3. Integration Tests (No Interface needed here)
In `InfrastructureTests.cs`, we test the **Concrete Implementation** (like `AdoNetCustomerRepository`).
- **Why**: We want to test the actual SQL and the actual connection. 
- **Result**: Here, we use the real class, not a mock.

## The AAA Pattern: How to Structure a Test
Every good test follows the **AAA** pattern. It makes tests readable and organized.

### 1. Arrange (The Setup)
This is where you prepare everything. You create your objects, set up your fakes (Mocks), and define your input data.
- *Goal*: Get the "World" ready for the test.

### 2. Act (The Action)
This is the **single line** of code that does the thing you want to test. You call the method or trigger the behavior.
- *Goal*: Execute the logic.

### 3. Assert (The Check)
This is where you verify the result. Did it return the right value? Did it throw the right error?
- *Goal*: Prove the test passed or failed.

#### Example from `DomainTests.cs`:
```csharp
[Fact]
public void Customer_Name_Should_Not_Contain_Numbers()
{
    // --- ARRANGE ---
    var customer = new Customer(new LeadValidationStrategy())
    {
        CustomerName = "John123", // The "Bad" data
        PhoneNumber = "1234567890"
    };

    // --- ACT ---
    // We call the Validate method which we expect to fail
    var action = () => customer.Validate();

    // --- ASSERT ---
    // We check if it threw the EXACT right error message
    Should.Throw<ArgumentException>(action)
          .Message.ShouldBe("Customer Name cannot contain numbers.");
}
```

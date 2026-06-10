using System.Diagnostics;
// Step 1 — See What the Compiler Catches 

//This is how the legacy system declared region — no indication it could be empty 
//string region = null;  // Compiler warning CS8600 
//Console.WriteLine(region.ToUpper()); // Compiler warning CS8602 

//step 2 - fix it Three ways

//fix - Declare the variable as nullable with '?'
string? region = null; 
//If region is null, ToUpper() never executes. No crash

string? upperRegion = region?.ToUpper(); 
Console.WriteLine($"Region (conditional): {upperRegion}");

string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

//Step 3 — Declare The First TMS Variables 
Console.WriteLine("\n========== NULL SAFETY DEMO ==========");
string studentName = "Abeba"; 
string studentId = "STU-001"; 
int enrollmentCount = 3; 
decimal grantAmount = 1999.99m;  // 'm' suffix marks a decimal literal 
DateTime enrolledAt = DateTime.UtcNow; 
string? campusRegion = null;

Console.WriteLine($"Student:   {studentName} ({studentId})");
Console.WriteLine($"Courses:   {enrollmentCount}"); 
Console.WriteLine($"Grant:     {grantAmount:F2}"); 
Console.WriteLine($"Enrolled:  {enrolledAt:yyyy-MM-dd}"); 
Console.WriteLine($"Campus:    {campusRegion ?? "Not assigned"}"); 

//================================================================
//2: The Ministry Audit Failure (LO 1.2: Primitives)
//=================================================================

// Step 1- See the Bug
// Legacy implementation — the bug that caused the audit failure
// double grantPerStudent = 1999.99; 
// double totalAllocation = grantPerStudent * 100_000;

// Step2 - Fixed implementation — exact financial math 
decimal grantPerStudent = 1999.99m; 
decimal totalAllocation = grantPerStudent * 100_000m;

Console.WriteLine($"\nTotal allocated (decimal): {totalAllocation}"); 
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}\n"); 


var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow); 
Console.WriteLine(enrollment); 

// Non-destructive copy — creates a NEW record with one field changed 
var corrected = enrollment with { CourseCode = "CS-402" }; 
Console.WriteLine(corrected);

// Value equality — two records with the same data are equal
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt); 
Console.WriteLine($"Same data? {enrollment == duplicate}");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 }; 
Console.WriteLine($"\nCourse: {course.Title} (Capacity: {course.Capacity})"); 

// Invalid Capacity should throw
try
{
    course.Capacity = -5;
}
 
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Invalid title — should throw 
try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

var s = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m }; 
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

//These should throw appropriate exception with a clear message
//new Student { Id = "S2", Name = "", Age = 20, GPA = 3.0m };         
// new Student { Id = "S3", Name = "Test", Age = 12, GPA = 3.0m };   
// new Student { Id = "S4", Name = "Test", Age = 20, GPA = 5.0m }; 

//Writing the Polymorphic Report
void PrintGradeReport(IEnumerable<IGradable> assessments)
{
     Console.WriteLine("\n--- Grade Report ---"); 
    foreach (var item in assessments) 
    { 
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%"); 
    }
}

// Testing  — one array holds two completely different types 
IGradable[] cohortAssessments = [ 
    new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 }, 
    new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m } 
];
PrintGradeReport(cohortAssessments);
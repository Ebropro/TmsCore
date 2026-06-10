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

//=============session2==================//

var service = new EnrollmentService();
// Test 1: Valid registration 
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m }; 
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 }; 
var result = service.ProcessRegistration(validStudent, validCourse); 
Console.WriteLine($"\nEnrolled: {result.StudentId} in {result.CourseCode}");


//  Test 2: NULL STUDENT 

try
{
     service.ProcessRegistration(null, validCourse);
}

catch (ArgumentNullException ex)
{
     Console.WriteLine($"Guard caught: {ex.ParamName}"); 

}

// TEST 3 - FULL COURSE SHOULD THROW
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 }; 
fullCourse.EnrolledCount = 1;
try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Business rule: {ex.Message}\n");
}

//  The Analytics Dashboard (LO 1.5: Collections & LINQ)
//// C# 12+ Collection Expressions to initialize lists

List <Student> students = [
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m }, 
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m }, 
    new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m }, 
    new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m }, 
    new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m }, 
    new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m }, 
    new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m }, 
    new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m } 

];
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)// Extract students where GPA is >= 3.5m
    .OrderByDescending(s => s.GPA)// Sort the remaining students by GPA descending
    .Select(s => s.Name)// Project the result so we only keep the 'Name' string
    .ToList();// Materialize the lazy query into a concrete List




Console.WriteLine($"Found {leaderboard.Count} Honors Students:");

foreach (var name in leaderboard)
{
    Console.WriteLine($"- {name}");
}

decimal averageGpa = students.Average(s => s.GPA);

Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");

var standingGroups = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    _ => "Academic Warning"
});

Console.WriteLine("\n--- Academic Standing Report ---");

foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");

    //foreach (var student in group)-> fixed to:
    foreach (var student in group.OrderByDescending(s => s.GPA))
    {
        Console.WriteLine($"   {student.Name}  GPA: {student.GPA}");
    }
}

string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];

string[] allCourses =[..backendCourses, ..frontendCourses, "Capstone"];

Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}\n");






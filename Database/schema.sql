-- نظام إدارة الامتحانات 
-- جدول سجلات الحضور

-- إنشاء جدول سجلات الحضور
CREATE TABLE AttendanceRecords (
    RecordID INT PRIMARY KEY,
    ExamID INT NOT NULL,
    StudentID INT NOT NULL,
    AttendanceStatus NVARCHAR(20) NOT NULL,
    RecordedByInvigilatorID INT NOT NULL,
    Timestamp DATETIME NOT NULL,
    SeatNumber INT NOT NULL,
    CONSTRAINT CHK_AttendanceStatus CHECK (AttendanceStatus IN ('Present', 'Absent', 'Excused'))
);

-- إنشاء الفهارس لتحسين الأداء
CREATE INDEX IX_AttendanceRecords_ExamID ON AttendanceRecords(ExamID);
CREATE INDEX IX_AttendanceRecords_StudentID ON AttendanceRecords(StudentID);

using System;

namespace ExamManagementSystem.Core
{
    public enum AttendanceStatus
    {
        Present,
        Absent,
        Excused
    }

    public class AttendanceRecord
    {
        public int RecordID { get; private set; }
        public int ExamID { get; set; }
        public int StudentID { get; private set; }
        public AttendanceStatus Status { get; private set; }
        public int RecordedByInvigilatorID { get; private set; }
        public DateTime Timestamp { get; private set; }
        public int SeatNumber { get; private set; }

        public bool MarkAbsent(int studentId, int invigilatorId, int seatNumber, int examId)
        {
            if (studentId <= 0)
                throw new ArgumentException("Student ID must be greater than 0");
            
            if (invigilatorId <= 0)
                throw new ArgumentException("Invigilator ID must be greater than 0");
            
            if (seatNumber <= 0)
                throw new ArgumentException("Seat number must be greater than 0");
            
            if (examId <= 0)
                throw new ArgumentException("Exam ID must be greater than 0");

            StudentID = studentId;
            RecordedByInvigilatorID = invigilatorId;
            SeatNumber = seatNumber;
            ExamID = examId;
            Status = AttendanceStatus.Absent;
            Timestamp = DateTime.Now;
            RecordID = new Random().Next(100000, 999999);

            return true;
        }

        public bool MarkPresent(int studentId, int invigilatorId, int seatNumber, int examId)
        {
            if (studentId <= 0)
                throw new ArgumentException("Student ID must be greater than 0");
            
            if (invigilatorId <= 0)
                throw new ArgumentException("Invigilator ID must be greater than 0");
            
            if (seatNumber <= 0)
                throw new ArgumentException("Seat number must be greater than 0");
            
            if (examId <= 0)
                throw new ArgumentException("Exam ID must be greater than 0");

            StudentID = studentId;
            RecordedByInvigilatorID = invigilatorId;
            SeatNumber = seatNumber;
            ExamID = examId;
            Status = AttendanceStatus.Present;
            Timestamp = DateTime.Now;
            RecordID = new Random().Next(100000, 999999);

            return true;
        }

        public string GetAttendanceStatusText()
        {
            return Status switch
            {
                AttendanceStatus.Present => "حاضر",
                AttendanceStatus.Absent => "غائب",
                AttendanceStatus.Excused => "معذور",
                _ => "غير معروف"
            };
        }

        public bool IsValidRecord()
        {
            return RecordID > 0 && StudentID > 0 && RecordedByInvigilatorID > 0 && SeatNumber > 0 && ExamID > 0;
        }
    }
}
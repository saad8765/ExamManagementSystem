using Xunit;
using System;

namespace ExamManagementSystem.Core.Tests
{
    public class AttendanceRecordTests
    {
        [Fact]
        public void MarkAbsent_ShouldSucceed_WhenValidDataProvided()
        {
            var record = new AttendanceRecord();
            bool result = record.MarkAbsent(20230001, 1001, 15, 5001);

            Assert.True(result);
            Assert.Equal(20230001, record.StudentID);
            Assert.Equal(AttendanceStatus.Absent, record.Status);
        }

        [Fact]
        public void MarkPresent_ShouldSucceed_WhenValidDataProvided()
        {
            var record = new AttendanceRecord();
            bool result = record.MarkPresent(20230002, 1002, 8, 5001);

            Assert.True(result);
            Assert.Equal(AttendanceStatus.Present, record.Status);
        }

        [Fact]
        public void MarkAbsent_ShouldThrowException_WhenStudentIdIsInvalid()
        {
            var record = new AttendanceRecord();
            Assert.Throws<ArgumentException>(() => record.MarkAbsent(0, 1001, 15, 5001));
        }

        [Fact]
        public void MarkPresent_ShouldThrowException_WhenSeatNumberIsInvalid()
        {
            var record = new AttendanceRecord();
            Assert.Throws<ArgumentException>(() => record.MarkPresent(20230001, 1001, -5, 5001));
        }

        [Fact]
        public void IsValidRecord_ShouldReturnTrue_AfterMarkingAbsent()
        {
            var record = new AttendanceRecord();
            record.MarkAbsent(20230003, 1003, 22, 5002);
            bool isValid = record.IsValidRecord();
            Assert.True(isValid);
        }

        [Fact]
        public void GetAttendanceStatusText_ShouldReturnAbsent_WhenStatusIsAbsent()
        {
            var record = new AttendanceRecord();
            record.MarkAbsent(20230001, 1001, 15, 5001);
            string result = record.GetAttendanceStatusText();
            Assert.Equal("غائب", result);
        }
    }
}
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DENTAL.Migrations
{
    public partial class InitialClinic : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 1,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), "فحص طبي شامل", "فحص عام" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 2,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 8, 30, 0, 0, DateTimeKind.Unspecified), "فحص ضغط الدم", "قياس ضغط الدم" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 3,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "تحليل سكر سريع", "فحص سكر الدم" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 4,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 9, 30, 0, 0, DateTimeKind.Unspecified), "استشارة مع طبيب عام", "استشارة طبية" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 5,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "تشخيص وعلاج أعراض الزكام", "علاج نزلة برد" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 6,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 10, 30, 0, 0, DateTimeKind.Unspecified), "فحص الجهاز الهضمي", "آلام المعدة" });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "Date", "Description", "Title" },
                values: new object[,]
                {
                    { 7, new DateTime(2025, 9, 15, 11, 0, 0, 0, DateTimeKind.Unspecified), "متابعة صحة الأطفال", "فحص أطفال" },
                    { 8, new DateTime(2025, 9, 15, 11, 30, 0, 0, DateTimeKind.Unspecified), "تجديد أدوية مزمنة", "تجديد وصفة طبية" },
                    { 9, new DateTime(2025, 9, 15, 12, 0, 0, 0, DateTimeKind.Unspecified), "تشخيص أسباب التعب", "فحص تعب وإرهاق" },
                    { 10, new DateTime(2025, 9, 15, 12, 30, 0, 0, DateTimeKind.Unspecified), "تشخيص الحمى", "فحص حرارة" }
                });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 1,
                columns: new[] { "Email", "Name", "Phone" },
                values: new object[] { "sami@gmail.com", "Sami", "059900001" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 2,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "eyad@gmail.com", "Eyad", "123", "059900002" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 3,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "qais@gmail.com", "Qais", "123", "059900003" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 4,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "ahmad@gmail.com", "Ahmad", "123", "059900004" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 5,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "mohammad@gmail.com", "Mohammad", "123", "059900005" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 6,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "yousef@gmail.com", "Yousef", "123", "059900006" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 7,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "omar@gmail.com", "Omar", "123", "059900007" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 8,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "ali@gmail.com", "Ali", "123", "059900008" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 9,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "hassan@gmail.com", "Hassan", "123", "059900009" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 10,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "khaled@gmail.com", "Khaled", "123", "059900010" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 1,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 7, 0, 0, 0, DateTimeKind.Unspecified), "Routine cleaning", "Dental Cleaning" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 2,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Cavity filling", "Tooth Filling" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 3,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Braces adjustment", "Orthodontic Check" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 4,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 11, 0, 0, 0, DateTimeKind.Unspecified), "Cosmetic whitening", "Teeth Whitening" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 5,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Endodontic treatment", "Root Canal" });

            migrationBuilder.UpdateData(
                table: "Appointments",
                keyColumn: "AppointmentId",
                keyValue: 6,
                columns: new[] { "Date", "Description", "Title" },
                values: new object[] { new DateTime(2025, 9, 15, 13, 0, 0, 0, DateTimeKind.Unspecified), "General dental consultation", "Consultation" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 1,
                columns: new[] { "Email", "Name", "Phone" },
                values: new object[] { "ahmad@gmail.com", "Salah", "059874321" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 2,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "sara@gmail.com", "Sara", "223", "05943881" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 3,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "omar@gmail.com", "Omar", "445", "059370321" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 4,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "wael@gmail.com", "Wael", "545", "059370300" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 5,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "sana@gmail.com", "Sana", "745", "059399921" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 6,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "rama@gmail.com", "Rama", "775", "059370997" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 7,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "sama@gmail.com", "Sama", "770", "059370666" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 8,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "mohmad@gmail.com", "Mohmad", "664", "05987308" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 9,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "foad@gmail.com", "Foad", "657", "059399821" });

            migrationBuilder.UpdateData(
                table: "Patients",
                keyColumn: "PatientId",
                keyValue: 10,
                columns: new[] { "Email", "Name", "Password", "Phone" },
                values: new object[] { "mostafa@gmail.com", "Mostafa", "145", "059399443" });
        }
    }
}

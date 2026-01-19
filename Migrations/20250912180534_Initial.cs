using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DENTAL.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    PatientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.PatientId);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "Date", "Description", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 15, 7, 0, 0, 0, DateTimeKind.Unspecified), "Routine cleaning", "Dental Cleaning" },
                    { 2, new DateTime(2025, 9, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Cavity filling", "Tooth Filling" },
                    { 3, new DateTime(2025, 9, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Braces adjustment", "Orthodontic Check" },
                    { 4, new DateTime(2025, 9, 15, 11, 0, 0, 0, DateTimeKind.Unspecified), "Cosmetic whitening", "Teeth Whitening" },
                    { 5, new DateTime(2025, 9, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Endodontic treatment", "Root Canal" },
                    { 6, new DateTime(2025, 9, 15, 13, 0, 0, 0, DateTimeKind.Unspecified), "General dental consultation", "Consultation" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "Email", "Name", "Password", "Phone" },
                values: new object[,]
                {
                    { 1, "ahmad@gmail.com", "Salah", "123", "059874321" },
                    { 2, "sara@gmail.com", "Sara", "223", "05943881" },
                    { 3, "omar@gmail.com", "Omar", "445", "059370321" },
                    { 4, "wael@gmail.com", "Wael", "545", "059370300" },
                    { 5, "sana@gmail.com", "Sana", "745", "059399921" },
                    { 6, "rama@gmail.com", "Rama", "775", "059370997" },
                    { 7, "sama@gmail.com", "Sama", "770", "059370666" },
                    { 8, "mohmad@gmail.com", "Mohmad", "664", "05987308" },
                    { 9, "foad@gmail.com", "Foad", "657", "059399821" },
                    { 10, "mostafa@gmail.com", "Mostafa", "145", "059399443" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_AppointmentId",
                table: "Bookings",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_PatientId",
                table: "Bookings",
                column: "PatientId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Patients");
        }
    }
}

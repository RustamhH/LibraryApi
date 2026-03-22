using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace LibraryApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(maxLength: 200, nullable: false),
                    Author = table.Column<string>(maxLength: 150, nullable: false),
                    ISBN = table.Column<string>(maxLength: 20, nullable: false),
                    Genre = table.Column<string>(maxLength: 80, nullable: false),
                    PublishedYear = table.Column<int>(nullable: false),
                    TotalCopies = table.Column<int>(nullable: false),
                    AvailableCopies = table.Column<int>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Books", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Borrowers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(maxLength: 150, nullable: false),
                    Email = table.Column<string>(maxLength: 200, nullable: false),
                    Phone = table.Column<string>(maxLength: 20, nullable: false),
                    MembershipNumber = table.Column<string>(maxLength: 20, nullable: false),
                    MemberSince = table.Column<DateTime>(nullable: false),
                    IsActive = table.Column<bool>(nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Borrowers", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Loans",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                    BookId = table.Column<int>(nullable: false),
                    BorrowerId = table.Column<int>(nullable: false),
                    BorrowedAt = table.Column<DateTime>(nullable: false),
                    DueDate = table.Column<DateTime>(nullable: false),
                    ReturnedAt = table.Column<DateTime>(nullable: true),
                    Status = table.Column<string>(nullable: false),
                    Notes = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loans", x => x.Id);
                    table.ForeignKey("FK_Loans_Books_BookId", x => x.BookId, "Books", "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_Loans_Borrowers_BorrowerId", x => x.BorrowerId, "Borrowers", "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData("Books", new[] { "Id","Title","Author","ISBN","Genre","PublishedYear","TotalCopies","AvailableCopies","CreatedAt" }, new object[,]
            {
                { 1, "Clean Code", "Robert C. Martin", "978-0132350884", "Software Engineering", 2008, 3, 3, new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) },
                { 2, "The Pragmatic Programmer", "David Thomas, Andrew Hunt", "978-0135957059", "Software Engineering", 2019, 2, 2, new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) },
                { 3, "Design Patterns", "Gang of Four", "978-0201633610", "Software Engineering", 1994, 2, 1, new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) },
                { 4, "Dune", "Frank Herbert", "978-0441013593", "Sci-Fi", 1965, 4, 3, new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) }
            });

            migrationBuilder.InsertData("Borrowers", new[] { "Id","FullName","Email","Phone","MembershipNumber","MemberSince","IsActive" }, new object[,]
            {
                { 1, "Rustam Aliyev", "rustam@example.com", "+994501234567", "LIB-0001", new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc), true },
                { 2, "Leyla Mammadova", "leyla@example.com", "+994557654321", "LIB-0002", new DateTime(2024,2,1,0,0,0,DateTimeKind.Utc), true }
            });

            migrationBuilder.InsertData("Loans", new[] { "Id","BookId","BorrowerId","BorrowedAt","DueDate","ReturnedAt","Status","Notes" }, new object[,]
            {
                { 1, 3, 1, new DateTime(2025,3,1,0,0,0,DateTimeKind.Utc), new DateTime(2025,3,15,0,0,0,DateTimeKind.Utc), null, "Active", null }
            });

            migrationBuilder.CreateIndex("IX_Books_ISBN", "Books", "ISBN", unique: true);
            migrationBuilder.CreateIndex("IX_Borrowers_Email", "Borrowers", "Email", unique: true);
            migrationBuilder.CreateIndex("IX_Borrowers_MembershipNumber", "Borrowers", "MembershipNumber", unique: true);
            migrationBuilder.CreateIndex("IX_Loans_BookId", "Loans", "BookId");
            migrationBuilder.CreateIndex("IX_Loans_BorrowerId", "Loans", "BorrowerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("Loans");
            migrationBuilder.DropTable("Books");
            migrationBuilder.DropTable("Borrowers");
        }
    }
}

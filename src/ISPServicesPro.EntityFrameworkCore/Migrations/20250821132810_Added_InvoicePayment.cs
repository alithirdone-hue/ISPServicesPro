using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ISPServicesPro.Migrations
{
    /// <inheritdoc />
    public partial class Added_InvoicePayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppInvoicePayments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PhoneNumberPaidFor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscriberMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<double>(type: "float", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MoneyTransactionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppInvoicePayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppInvoicePayments_AppMoneyTransactions_MoneyTransactionId",
                        column: x => x.MoneyTransactionId,
                        principalTable: "AppMoneyTransactions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppInvoicePayments_AppPeople_PersonId",
                        column: x => x.PersonId,
                        principalTable: "AppPeople",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppInvoicePayments_MoneyTransactionId",
                table: "AppInvoicePayments",
                column: "MoneyTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_AppInvoicePayments_PersonId",
                table: "AppInvoicePayments",
                column: "PersonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppInvoicePayments");
        }
    }
}

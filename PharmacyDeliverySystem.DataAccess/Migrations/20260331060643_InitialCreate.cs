using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyDeliverySystem.DataAcess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__A4AE64B8BD45E9D6", x => x.CustomerID);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryRun",
                columns: table => new
                {
                    RunId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RiderId = table.Column<int>(type: "INTEGER", nullable: false),
                    StartAt = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    EndAt = table.Column<DateTime>(type: "smalldatetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Delivery__A259D4DDCE4D248D", x => x.RunId);
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                columns: table => new
                {
                    PayId = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    METHOD = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Payment__EE8FCECF75FDE81D", x => x.PayId);
                });

            migrationBuilder.CreateTable(
                name: "Pharmacy",
                columns: table => new
                {
                    PharmId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Pharmacy__16360C7F04B4C542", x => x.PharmId);
                });

            migrationBuilder.CreateTable(
                name: "SoftDeleted",
                columns: table => new
                {
                    ProId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Barcode = table.Column<string>(type: "TEXT", nullable: true),
                    Brand = table.Column<string>(type: "TEXT", nullable: true),
                    VAT_Rate = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Dosage = table.Column<string>(type: "TEXT", nullable: true),
                    PharmId = table.Column<int>(type: "INTEGER", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    OldPrice = table.Column<decimal>(type: "TEXT", nullable: true),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    DrugType = table.Column<string>(type: "TEXT", nullable: true),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoftDeleted", x => x.ProId);
                });

            migrationBuilder.CreateTable(
                name: "Refund",
                columns: table => new
                {
                    RefId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Amount = table.Column<int>(type: "INTEGER", nullable: true),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    PayId = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Refund__2D2A2CF13D79525D", x => x.RefId);
                    table.ForeignKey(
                        name: "FK__Refund__PayId__619B8048",
                        column: x => x.PayId,
                        principalTable: "Payment",
                        principalColumn: "PayId");
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Price = table.Column<double>(type: "REAL", nullable: true),
                    Quantity = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    PharmId = table.Column<int>(type: "INTEGER", nullable: true),
                    RunId = table.Column<int>(type: "INTEGER", nullable: true),
                    Pdf_Url = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Invoice_No = table.Column<int>(type: "INTEGER", nullable: true),
                    TotalPrice = table.Column<double>(type: "REAL", nullable: true),
                    Payment_id = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Customer_id = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Orders__C3905BAF842C6638", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_Orders_Customer",
                        column: x => x.Customer_id,
                        principalTable: "Customer",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_Orders_Payment",
                        column: x => x.Payment_id,
                        principalTable: "Payment",
                        principalColumn: "PayId");
                    table.ForeignKey(
                        name: "FK__Orders__PharmId__4D94879B",
                        column: x => x.PharmId,
                        principalTable: "Pharmacy",
                        principalColumn: "PharmId");
                    table.ForeignKey(
                        name: "FK__Orders__RunId__4E88ABD4",
                        column: x => x.RunId,
                        principalTable: "DeliveryRun",
                        principalColumn: "RunId");
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Barcode = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    Brand = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    VAT_Rate = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Dosage = table.Column<string>(type: "TEXT", maxLength: 40, nullable: true),
                    PharmId = table.Column<int>(type: "INTEGER", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    DrugType = table.Column<string>(type: "TEXT", nullable: true),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PRODUCTS__62029590CEE37925", x => x.ProId);
                    table.ForeignKey(
                        name: "FK__PRODUCTS__PharmI__59063A47",
                        column: x => x.PharmId,
                        principalTable: "Pharmacy",
                        principalColumn: "PharmId");
                });

            migrationBuilder.CreateTable(
                name: "Chat",
                columns: table => new
                {
                    chatId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Channel = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    OrderID = table.Column<int>(type: "INTEGER", nullable: true),
                    Customer_id = table.Column<int>(type: "INTEGER", nullable: true),
                    Pharmacy_id = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Chat__826385AD5136740D", x => x.chatId);
                    table.ForeignKey(
                        name: "FK_Chat_Customer",
                        column: x => x.Customer_id,
                        principalTable: "Customer",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK_Chat_Pharmacy",
                        column: x => x.Pharmacy_id,
                        principalTable: "Pharmacy",
                        principalColumn: "PharmId");
                    table.ForeignKey(
                        name: "FK__Chat__OrderID__5EBF139D",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "OrderID");
                });

            migrationBuilder.CreateTable(
                name: "Prescription",
                columns: table => new
                {
                    PreId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Image = table.Column<string>(type: "TEXT", unicode: false, maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CustomerID = table.Column<int>(type: "INTEGER", nullable: false),
                    PharmId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Prescrip__7024CEC96EDAC11B", x => x.PreId);
                    table.ForeignKey(
                        name: "FK__Prescript__Custo__5165187F",
                        column: x => x.CustomerID,
                        principalTable: "Customer",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK__Prescript__Order__534D60F1",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "OrderID");
                    table.ForeignKey(
                        name: "FK__Prescript__Pharm__52593CB8",
                        column: x => x.PharmId,
                        principalTable: "Pharmacy",
                        principalColumn: "PharmId");
                });

            migrationBuilder.CreateTable(
                name: "QRConfirmation",
                columns: table => new
                {
                    QR_Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "smalldatetime", nullable: true),
                    EXP_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    CustomerID = table.Column<int>(type: "INTEGER", nullable: true),
                    DeliveryRunId = table.Column<int>(type: "INTEGER", nullable: true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: true),
                    IsScanned = table.Column<bool>(type: "INTEGER", nullable: false),
                    ScannedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ScannedBy = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__QRConfir__7491345D2085C5B7", x => x.QR_Id);
                    table.ForeignKey(
                        name: "FK_QRConfirmation_DeliveryRun",
                        column: x => x.DeliveryRunId,
                        principalTable: "DeliveryRun",
                        principalColumn: "RunId");
                    table.ForeignKey(
                        name: "FK_QRConfirmation_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderID");
                    table.ForeignKey(
                        name: "FK__QRConfirm__Custo__6C190EBB",
                        column: x => x.CustomerID,
                        principalTable: "Customer",
                        principalColumn: "CustomerID");
                });

            migrationBuilder.CreateTable(
                name: "Return",
                columns: table => new
                {
                    ReturnId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    OrderID = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Returnn_F445E9A86A4CD3B7", x => x.ReturnId);
                    table.ForeignKey(
                        name: "FK_Return_Orders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "OrderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                columns: table => new
                {
                    Product_id = table.Column<int>(type: "INTEGER", nullable: false),
                    Order_id = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18, 0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => new { x.Product_id, x.Order_id });
                    table.ForeignKey(
                        name: "FK_OrderItem_Orders_Order_id",
                        column: x => x.Order_id,
                        principalTable: "Orders",
                        principalColumn: "OrderID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItem_Products_Product_id",
                        column: x => x.Product_id,
                        principalTable: "Products",
                        principalColumn: "ProId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    MessageId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ChatId = table.Column<int>(type: "INTEGER", nullable: false),
                    SenderType = table.Column<string>(type: "TEXT", nullable: false),
                    MessageText = table.Column<string>(type: "TEXT", nullable: false),
                    SentAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsRead = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.MessageId);
                    table.ForeignKey(
                        name: "FK_ChatMessages_Chat_ChatId",
                        column: x => x.ChatId,
                        principalTable: "Chat",
                        principalColumn: "chatId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chat_Customer_id",
                table: "Chat",
                column: "Customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_Chat_OrderID",
                table: "Chat",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Chat_Pharmacy_id",
                table: "Chat",
                column: "Pharmacy_id");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ChatId",
                table: "ChatMessages",
                column: "ChatId");

            migrationBuilder.CreateIndex(
                name: "UQ__Customer__85FB4E385642804D",
                table: "Customer",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_Order_id",
                table: "OrderItem",
                column: "Order_id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Customer_id",
                table: "Orders",
                column: "Customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Payment_id",
                table: "Orders",
                column: "Payment_id");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PharmId",
                table: "Orders",
                column: "PharmId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_RunId",
                table: "Orders",
                column: "RunId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescription_CustomerID",
                table: "Prescription",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Prescription_OrderID",
                table: "Prescription",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Prescription_PharmId",
                table: "Prescription",
                column: "PharmId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_PharmId",
                table: "Products",
                column: "PharmId");

            migrationBuilder.CreateIndex(
                name: "IX_QRConfirmation_CustomerID",
                table: "QRConfirmation",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_QRConfirmation_DeliveryRunId",
                table: "QRConfirmation",
                column: "DeliveryRunId");

            migrationBuilder.CreateIndex(
                name: "IX_QRConfirmation_OrderId",
                table: "QRConfirmation",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Refund_PayId",
                table: "Refund",
                column: "PayId");

            migrationBuilder.CreateIndex(
                name: "IX_Return_OrderID",
                table: "Return",
                column: "OrderID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "OrderItem");

            migrationBuilder.DropTable(
                name: "Prescription");

            migrationBuilder.DropTable(
                name: "QRConfirmation");

            migrationBuilder.DropTable(
                name: "Refund");

            migrationBuilder.DropTable(
                name: "Return");

            migrationBuilder.DropTable(
                name: "SoftDeleted");

            migrationBuilder.DropTable(
                name: "Chat");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "Payment");

            migrationBuilder.DropTable(
                name: "Pharmacy");

            migrationBuilder.DropTable(
                name: "DeliveryRun");
        }
    }
}

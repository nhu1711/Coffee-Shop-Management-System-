# FINAL PROJECT SUBMISSION

**Course:** Software Design Patterns  
**Lecturer:** MSc. Nguyen Tran Thi Van  

---

## Project Title
**Developing a Coffee Shop Management System Using Software Design Patterns**

---

## Group 03 Members

| Student ID | Full Name |
|---|---|
| 23110019 | Huỳnh Gia Hân |
| 23110051 | Trần Thị Tố Như |
| 23110065 | Mai Trần Thùy Trang |
| 23110004 | Võ Nguyễn Ngọc Bích |

---

## Project Overview
This project is a Coffee Shop Management System developed for the Software Design Patterns course.  
The system demonstrates the practical application of the following design patterns:

- **Singleton Pattern**: used for system configuration management and current user session
- **Decorator Pattern**: used for beverage customization such as size upgrades and paid add-ons
- **Strategy Pattern**: used for promotion calculation and payment method handling
- **Observer Pattern**: used for real-time order status notification between cashier and bartender

The main implemented workflow includes:

- Login and role-based access
- Beverage ordering and customization
- Promotion and payment processing
- Invoice display
- Order status handling between cashier and bartender

---

## Submission Links

- **Source Code (Google Drive):** https://drive.google.com/drive/u/1/folders/1ufdSyOr7gvERIPyw1xbGYZxEXwfNO1pT
- **YouTube Demonstration Video:** https://youtu.be/zLt-TZQcbWQ

---

## Database Setup Guide

### 1. Restore Database
1. Copy the `.bak` backup file into the SQL Server **Backup** folder  
   Example: `C:\...\MSSQL\Backup`
2. Open **Microsoft SQL Server Management Studio**
3. Right-click **Databases** → choose **Restore Database...**
4. In **Source**, choose **Device**
5. Click the `...` button
6. Click **Add**
7. Select the correct `.bak` file
8. Click **OK** to restore the database

---

### 2. Connect Database in Visual Studio
1. Open the project in **Visual Studio**
2. Select the `.sln` file in the attached project folder
3. Open file: `DB/DBMain.cs`
4. Update the server name in the connection string  
   Example: `Data Source=localhost`
5. Save the file

---

## Notes
- In the **Business Layer (BS)**, database operations should be called through the **DB** layer.
- In the **Presentation Layer**, logic should be called through the **BS** layer.
- Please make sure SQL Server is running before opening the project.

---

## Thank You

Thank you for reviewing our final project.

## Project Drive Link: https://drive.google.com/drive/u/1/folders/1Mw3INNI6xuOZbgXP1nWhGFYRozLkvG2H

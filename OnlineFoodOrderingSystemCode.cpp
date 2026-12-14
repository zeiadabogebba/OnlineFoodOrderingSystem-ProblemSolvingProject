#include <iostream>
#include <fstream>
#include <string>
#include <iomanip>
#include <sstream>
using namespace std;

const int MAX_ITEMS = 50;
const int MAX_ORDERS = 100;
const int MAX_CATEGORIES = 10;
const int MAX_CUSTOMERS = 50;
const int MAX_ITEMS_PER_ORDER = 20;
const double TAX_RATE = 1.12;
const double DELIVERY_CHARGE = 50.0;

struct order{
    int itemId;
    string name;
    int quantity;
    double price;
};
enum OrderStatus {
    STATUS_PREPARING,
    STATUS_ON_THE_WAY,
    STATUS_DELIVERED
};
struct FinalOrder{
    int orderId;
    int customerId;
    OrderStatus status;
    double totalAmount;
    string deliveryAddress;
    int itemCount;
    order items[MAX_ITEMS_PER_ORDER];
};
struct customer{
    int id;
    string name;
    string email;
    string phonenumber;
    string address;
    FinalOrder orderHistory[MAX_ORDERS];
    int orderCount;
};
struct Menu{
    int id;
    string name;
    string category;
    double price;
    string curreny;
};

Menu menu[MAX_ITEMS];
customer customers[MAX_CUSTOMERS];
FinalOrder orders[MAX_ORDERS];
order cart[MAX_ITEMS_PER_ORDER];
int cartItemCount = 0;
int menuItemCount = 0;
int customerCount = 0;
int orderCount = 0;

string getStatusString(OrderStatus status);
void browseMenu();
void displayMenu(int currentCustomerId);
void displayMenuCategories();
void displayItemsByCategory(const string& category);
void manageCart(int customerId);
void viewCart();
void addToCart();
void removeFromCart();
void checkout(int customerId);
void updateOrderStatus(int orderId, OrderStatus newStatus);
bool isValidName(const string& name);
bool isValidEmail(const string& email);
bool isValidPhone(const string& phone);
void createAccount();
void orderHistory(int customerId);
void trackOrder(int customerId);
void manageAccounts(int customerId);
void saveOrders();
void saveCustomers();
void loadOrders();
void loadCustomers();

int main()
{
    browseMenu();
    loadCustomers();
    loadOrders();
    int choice;
    int currentCustomerId = -1;
    do {
        displayMenu(currentCustomerId);
        cout << "\nEnter your choice: ";
        cin >> choice;
        switch(choice) {
            case 1:
                createAccount();
                break;
            case 2: {
                cout << "\nEnter your customer ID: ";
                cin >> currentCustomerId;
                bool isValidCustomer = false;
                for (int i = 0; i < customerCount; i++) {
                    if (customers[i].id == currentCustomerId) {
                        isValidCustomer = true;
                        break;
                    }
                }
                if (isValidCustomer) {
                    cout << "\nLogin successful!\n";
                } else {
                    cout << "\nInvalid Customer ID. Please try again.\n";
                    currentCustomerId = -1;
                }
                break;}
            case 3:
                if (currentCustomerId == -1) {
                    cout << "\nPlease login first.\n";
                } else {
                    manageAccounts(currentCustomerId);
                }
                break;
            case 4:
                if (currentCustomerId == -1) {
                    cout << "\nPlease login first.\n";
                } else {
                    manageCart(currentCustomerId);
                }
                break;
            case 5:
                if (currentCustomerId == -1) {
                    cout << "\nPlease login first.\n";
                } else {
                    trackOrder(currentCustomerId);
                }
                break;
            case 6:
                if (currentCustomerId == -1) {
                    cout << "\nPlease login first.\n";
                } else {
                     orderHistory(currentCustomerId);
                }
                break;
            case 7:
                for (int i = 0; i < orderCount; i++) {
                    if (orders[i].status != STATUS_DELIVERED) {
                        updateOrderStatus(orders[i].orderId, STATUS_DELIVERED);
                    }
                }
                saveOrders();
                saveCustomers();
                cout << "\nThank you for using our system!\n";
                break;
            default:
                cout << "\nInvalid choice. Please try again.\n";
        }
    } while (choice != 7);
    return 0;
}

string getStatusString(OrderStatus status) {
    switch(status) {
        case STATUS_PREPARING: return "Preparing";
        case STATUS_ON_THE_WAY: return "On the Way";
        case STATUS_DELIVERED: return "Delivered";
        default: return "Unknown";
    }
}

void browseMenu(){
    menu[0] = {1, "Garlic Bread", "Appetizers", 60};
    menu[1] = {2, "Potato wedges", "Appetizers", 45};
    menu[2] = {3, "Mozzarella Sticks", "Appetizers", 90};
    menu[3] = {4, "Onion Rings", "Appetizers", 50};
    
    menu[4] = {5, "Sea Food Pasta", "Main Courses", 240};
    menu[5] = {6, "Steak", "Main Courses", 770};
    menu[6] = {7, "Lasagna", "Main Courses", 360};
    menu[7] = {8, "Pizza", "Main Courses", 210};
    
    menu[8] = {9, "Molten Cake", "Desserts", 140};
    menu[9] = {10, "Cheesecake", "Desserts", 90};
    menu[10] = {11, "Brownies", "Desserts", 160};
    menu[11] = {12, "Sundae", "Desserts", 80};
    
    menu[12] = {13, "Water", "Drinks", 15};
    menu[13] = {14, "Soda", "Drinks", 25};
    menu[14] = {15, "Ice tea", "Drinks", 85};
    menu[15] = {16, "Ice coffee", "Drinks", 120};

    menuItemCount = 16;
}

void displayMenu(int currentCustomerId){
    cout<<"\n\t====Welcome. Select. Order. Enjoy.====" << endl;
    if (currentCustomerId == -1)
        cout << "\t\t--> Not Logged In\n";
    else
        cout << "\t--> Logged In as Customer ID: " << currentCustomerId <<"\n";
    cout <<"--> Choose From The Following:" << endl;
    cout <<"1. Register" << endl;
    cout <<"2. Login" << endl;
    cout <<"3. Manage account" << endl;
    cout <<"4. Manage Cart" << endl;
    cout <<"5. Track Order Status" << endl;
    cout <<"6. View Order History" << endl;
    cout <<"7. Save all & exit" << endl;
}

void displayMenuCategories() {
    cout << "\n===== Menu Categories =====\n";
    cout << "1. Appetizers\n";
    cout << "2. Main Courses\n";
    cout << "3. Desserts\n";
    cout << "4. Drinks\n";
}

void displayItemsByCategory(const string& category) {
    cout << "\n===== " << category << " =====\n";
    for (int i = 0; i < menuItemCount; i++) {
        if (menu[i].category == category) {
            cout << menu[i].id << ". " << menu[i].name << " - " 
                 << fixed << setprecision(2) << menu[i].price << " EGP\n";
        }
    }
}

bool isValidName(const string& name) {
    for (char ch : name) {
        if (!(isalpha(ch) || isspace(ch))) {
            return false;
        }
    }
    return !name.empty();
}

bool isValidEmail(const string& email) {
    if (email.find('@') == string::npos) {
        return false;
    }
    bool hasLetter = false, hasDigit = false;
    for (char ch : email) {
        if (isalpha(ch)) hasLetter = true;
        else if (isdigit(ch)) hasDigit = true;
    }
    return hasLetter && hasDigit;
}

bool isValidPhone(const string& phone) {
    if (phone.empty()) return false;
    for (char ch : phone) {
        if (!isdigit(ch)) {
            return false;
        }
    }
    return true;
}

void createAccount() {
    if (customerCount >= MAX_CUSTOMERS) {
        cout << "\nCannot register more customers. System limit reached.\n";
        return;
    }
    customer newCustomer;
    newCustomer.id = customerCount + 1;
    newCustomer.orderCount = 0;
    cout << "\n===== Customer Registration =====\n";
    cin.ignore();
    string name;
    do {
        cout << "Enter your name (letters and spaces only): ";
        getline(cin, name);
        if (!isValidName(name)) {
            cout << "Invalid name! Please use only alphabetic characters and spaces.\n";
        }
    } while (!isValidName(name));
    newCustomer.name = name;
    string email;
    do {
        cout << "Enter your email (must contain '@', letters, and numbers): ";
        getline(cin, email);
        if (!isValidEmail(email)) {
            cout << "Invalid email! It must contain both letters, numbers, and '@'.\n";
        }
    } while (!isValidEmail(email));
    newCustomer.email = email;
    string phone;
    do {
        cout << "Enter your phone (digits only): ";
        getline(cin, phone);
        if (!isValidPhone(phone)) {
            cout << "Invalid phone! Use digits only.\n";
        }
    } while (!isValidPhone(phone));
    newCustomer.phonenumber = phone;
    cout << "Enter your address: ";
    getline(cin, newCustomer.address);
    customers[customerCount++] = newCustomer;
    cout << "\nRegistration successful! Your customer ID is: " << newCustomer.id << "\n";
}

void updateOrderStatus(int orderId, OrderStatus newStatus) {
    for (int i = 0; i < orderCount; i++) {
        if (orders[i].orderId == orderId) {
            orders[i].status = newStatus;
            for (int c = 0; c < customerCount; c++) {
                for (int h = 0; h < customers[c].orderCount; h++) {
                    if (customers[c].orderHistory[h].orderId == orderId) {
                        customers[c].orderHistory[h].status = newStatus;
                    }
                }
            }
            return;
        }
    }
    cout << "Order not found!\n";
}

void manageCart(int customerId) {
    int choice;
    do {
        cout << "\n=== Manage Cart ===\n";
        cout << "1. View Cart\n";
        cout << "2. Add Item\n";
        cout << "3. Remove Item\n";
        cout << "4. Checkout\n";
        cout << "5. Back to Main Menu\n";
        cout << "Enter your choice: ";
        cin >> choice;
        switch(choice) {
            case 1:
                viewCart();
                break;
            case 2:
                addToCart();
                break;
            case 3:
                removeFromCart();
                break;
            case 4:
                checkout(customerId);
            case 5:
                return;
            default:
                cout << "Invalid choice. Try again.\n";
        }
    } while (choice != 5);
}

void viewCart() {
    if (cartItemCount == 0) {
        cout << "\nYour cart is empty.\n";
        return;
    }
    cout << "\n=== Your Cart ===\n";
    double subtotal = 0.0;
    for (int i = 0; i < cartItemCount; i++) {
        cout << cart[i].itemId << ". " << cart[i].name << " x" << cart[i].quantity
             << " @ " << fixed << setprecision(2) << cart[i].price << " EGP\n";
        subtotal += cart[i].price * cart[i].quantity;
    }
    double tax = subtotal * TAX_RATE - subtotal;
    double total = subtotal + tax + DELIVERY_CHARGE;
    cout << "Subtotal: " << fixed << setprecision(2) << subtotal << " EGP\n";
    cout << "Tax (12%): " << fixed << setprecision(2) << tax << " EGP\n";
    cout << "Delivery: " << fixed << setprecision(2) << DELIVERY_CHARGE << " EGP\n";
    cout << "Total: " << fixed << setprecision(2) << total << " EGP\n";
}

void addToCart() {
    displayMenuCategories();
    int choice;
    cout << "Select category to browse (0 to cancel): ";
    cin >> choice;
    if (choice == 0) return;
    string categories[] = {"Appetizers", "Main Courses", "Desserts", "Drinks"};
    string selectedCategory = categories[choice - 1];
    displayItemsByCategory(selectedCategory);
    int itemId;
    cout << "Enter item ID to add to cart (0 to cancel): ";
    cin >> itemId;
    if (itemId == 0) return;
    bool found = false;
    for (int i = 0; i < menuItemCount; i++) {
        if (menu[i].id == itemId) {
            int quantity;
            cout << "Enter quantity: ";
            cin >> quantity;
            if (quantity <= 0) {
                cout << "Invalid quantity.\n";
                return;
            }
            if (cartItemCount >= MAX_ITEMS_PER_ORDER) {
                cout << "Cart full! Cannot add more items.\n";
                return;
            }
            cart[cartItemCount++] = {itemId, menu[i].name, quantity, menu[i].price};
            cout << menu[i].name << " x" << quantity << " added to cart.\n";
            found = true;
            break;
        }
    }
    if (!found) {
        cout << "Item not found.\n";
    }
}

void removeFromCart() {
    if (cartItemCount == 0) {
        cout << "\nYour cart is empty.\n";
        return;
    }
    viewCart();
    int index;
    cout << "Enter item index to remove (start with 1): ";
    cin >> index;
    if (index < 1 || index > cartItemCount) {
        cout << "Invalid index.\n";
        return;
    }
    for (int i = index - 1; i < cartItemCount - 1; i++) {
        cart[i] = cart[i + 1];
    }
    cartItemCount--;
    cout << "Item removed from cart.\n";
}

void checkout(int customerId) {
    if (cartItemCount == 0) {
        cout << "Cannot checkout. Your cart is empty.\n";
        return;
    }
    FinalOrder newOrder;
    newOrder.orderId = orderCount + 1;
    newOrder.customerId = customerId;
    newOrder.status = STATUS_PREPARING;
    newOrder.itemCount = cartItemCount;
    newOrder.totalAmount = 0.0;
    for (int i = 0; i < cartItemCount; i++) {
        newOrder.items[i] = cart[i];
        newOrder.totalAmount += cart[i].price * cart[i].quantity;
    }
    newOrder.totalAmount = newOrder.totalAmount * TAX_RATE + DELIVERY_CHARGE;
    cin.ignore();
    cout << "\nEnter delivery address: ";
    getline(cin, newOrder.deliveryAddress);
    int lastOrderId = -1;
    for (int i = 0; i < orderCount; i++) {
        if (orders[i].customerId == customerId) {
            lastOrderId = orders[i].orderId;
        }
    }
    if (lastOrderId != -1) {
        updateOrderStatus(lastOrderId, STATUS_DELIVERED);
    }
    orders[orderCount++] = newOrder;
    for (int i = 0; i < customerCount; i++) {
        if (customers[i].id == customerId) {
            if (customers[i].orderCount < MAX_ORDERS) {
                customers[i].orderHistory[customers[i].orderCount++] = newOrder;
            } else {
                cout << "Warning: Customer order history full.\n";
            }
            break;
        }
    }
    cartItemCount = 0;
    cout << "\nOrder placed successfully!\n";
    cout << "Order ID: " << newOrder.orderId << "\n";
    cout << "Total amount: " << fixed << setprecision(2) << newOrder.totalAmount << " EGP\n";
}

void orderHistory(int customerId) {
    cout << "\n===== Order History =====\n";
    bool found = false;
    for (int i = 0; i < customerCount; i++) {
        if (customers[i].id == customerId) {
            found = true;
            if (customers[i].orderCount == 0) {
                cout << "No orders found.\n";
            } else {
                for (int j = 0; j < customers[i].orderCount; j++) {
                    FinalOrder order = customers[i].orderHistory[j];
                    cout << "Order ID: " << order.orderId << "\n";
                    cout << "Status: " << getStatusString(order.status) << "\n";
                    cout << "Total: " << fixed << setprecision(2) << order.totalAmount << " EGP\n";
                    cout << "Items:\n";
                    for (int k = 0; k < order.itemCount; k++) {
                        cout << "  " << order.items[k].name << " x" << order.items[k].quantity
                             << " @ " << fixed << setprecision(2) << order.items[k].price << " EGP\n";
                    }
                    cout << "------------------------\n";
                }
            }
            break;
        }
    }
    if (!found) {
        cout << "Customer not found.\n";
    }
}

void trackOrder(int customerId){
    cout << "\n===== Track Order Status =====\n";
    bool found = false;
    for (int i = 0; i < customerCount; i++) {
        if (customers[i].id == customerId) {
            found = true;
            if (customers[i].orderCount == 0) {
                cout << "No orders found.\n";
            } else {
                cout << "Your current orders:\n";
                for (int j = 0; j < customers[i].orderCount; j++) {
                    FinalOrder order = customers[i].orderHistory[j];
                    cout << "Order ID: " << order.orderId << " - Status: " << getStatusString(order.status) << "\n";;
                }
            }
            break;
        }
    }
    if (!found) {
        cout << "Customer not found.\n";
    }
}

void manageAccounts(int customerId){
    cout << "\n===== Manage Account =====\n";
    int customerIndex = -1;
    for (int i = 0; i < customerCount; i++) {
        if (customers[i].id == customerId) {
            customerIndex = i;
            break;
        }
    }
    if (customerIndex == -1) {
        cout << "Customer not found." << endl;
        return;
    }
    cout << "1. View account details\n";
    cout << "2. Update account details\n";
    cout << "Enter your choice: ";
    int choice;
    cin >> choice;
    cin.ignore();
    if (choice == 1) {
        cout << "\nCustomer ID: " << customers[customerIndex].id << endl;
        cout << "Name: " << customers[customerIndex].name << endl;
        cout << "Email: " << customers[customerIndex].email << endl;
        cout << "Phone: " << customers[customerIndex].phonenumber << endl;
        cout << "Address: " << customers[customerIndex].address << endl;
    } else if (choice == 2) {
        string newName = customers[customerIndex].name;
        string newEmail = customers[customerIndex].email;
        string newPhone = customers[customerIndex].phonenumber;
        string newAddress = customers[customerIndex].address;
        while (true) {
            cout << "\nEnter new name (current: " << customers[customerIndex].name << ") or press Enter to keep: ";
            cin.ignore();
            getline(cin, newName);
            if (!newName.empty() && !isValidName(newName)) {
                cout << "Invalid name! Use only alphabetic characters and spaces.";
            } else {
                break;
            }
        }
        while (true) {
            cout << "\nEnter new email (current: " << customers[customerIndex].email << ") or press Enter to keep: ";
            getline(cin, newEmail);
            if (!newEmail.empty() && !isValidEmail(newEmail)) {
                cout << "Invalid email! Must contain '@', letters, and numbers.";
            } else {
                break;
            }
        }
        while (true) {
            cout << "\nEnter new phone (current: " << customers[customerIndex].phonenumber << ") or press Enter to keep: ";
            getline(cin, newPhone);
            if (!newPhone.empty() && !isValidPhone(newPhone)) {
                cout << "Invalid phone number. Digits only.";
            } else {
                break;
            }
        }
        cout << "\nEnter new address (current: " << customers[customerIndex].address << ") or press Enter to keep: ";
        getline(cin, newAddress);
        if (!newName.empty()) customers[customerIndex].name = newName;
        if (!newEmail.empty()) customers[customerIndex].email = newEmail;
        if (!newPhone.empty()) customers[customerIndex].phonenumber = newPhone;
        if (!newAddress.empty()) customers[customerIndex].address = newAddress;
        cout << "\nAccount updated successfully!\n";
    }
}

void saveOrders() {
    ofstream outFile("orders.txt");
    if (!outFile) {
        cout << "Error opening orders file for writing.\n";
        return;
    }
    for (int i = 0; i < orderCount; i++) {
        outFile << orders[i].orderId << ","
            << orders[i].customerId << ","
            << static_cast<int>(orders[i].status) << ","
            << fixed << setprecision(2) << orders[i].totalAmount << ","
            << orders[i].deliveryAddress << ","
            << orders[i].itemCount;
        for (int j = 0; j < orders[i].itemCount; j++) {
            outFile << "," << orders[i].items[j].itemId << ","
                << orders[i].items[j].name << ","
                << orders[i].items[j].quantity << ","
                << fixed << setprecision(2) << orders[i].items[j].price;
        }
        outFile << "\n";
    }
    outFile.close();
}

void saveCustomers() {
    ofstream outFile("customers.txt");
    if (!outFile) {
        cout << "Error opening customers file for writing.";
        return;
    }
    for (int i = 0; i < customerCount; i++) {
        outFile << customers[i].id << ","
                << customers[i].name << ","
                << customers[i].email << ","
                << customers[i].phonenumber << ","
                << customers[i].address << "\n";
    }
    outFile.close();
}

void loadOrders() {
    ifstream infile("orders.txt");
    if (!infile) {
        cout << "No orders file found. Starting fresh.\n";
        return;
    }
    string line;
    while (getline(infile, line) && orderCount < MAX_ORDERS) {
        istringstream iss(line);
        FinalOrder order;
        char comma;
        int tempStatus;
        int itemCount = 0;
        iss >> order.orderId >> comma
            >> order.customerId >> comma
            >> tempStatus >> comma
            >> order.totalAmount >> comma;
        order.status = static_cast<OrderStatus>(tempStatus);
        getline(iss, order.deliveryAddress, ',');
        iss >> itemCount;
        order.itemCount = 0;
        for (int i = 0; i < itemCount && i < MAX_ITEMS_PER_ORDER; i++) {
            order.items[i].itemId = -1;
            order.items[i].name.clear();
            order.items[i].quantity = 0;
            order.items[i].price = 0.0;
            iss >> comma >> order.items[i].itemId >> comma;
            getline(iss, order.items[i].name, ',');
            iss >> order.items[i].quantity >> comma >> fixed >> setprecision(2) >> order.items[i].price;
            order.itemCount++;
        }
        orders[orderCount++] = order;
        for (int c = 0; c < customerCount; c++) {
            if (customers[c].id == order.customerId) {
                if (customers[c].orderCount < MAX_ORDERS) {
                    customers[c].orderHistory[customers[c].orderCount++] = order;
                }
                break;
            }
        }
    }
    infile.close();
}

void loadCustomers() {
    ifstream infile("customers.txt");
    if (!infile) {
        cout << "No customer file found. Starting fresh.\n";
        return;
    }
    string line;
    while (getline(infile, line) && customerCount < MAX_CUSTOMERS) {
        istringstream iss(line);
        customer newCustomer;
        char comma;
        iss >> newCustomer.id >> comma;
        getline(iss, newCustomer.name, ',');
        getline(iss, newCustomer.email, ',');
        getline(iss, newCustomer.phonenumber, ',');
        getline(iss, newCustomer.address);
        newCustomer.orderCount = 0;
        customers[customerCount++] = newCustomer;
    }
    infile.close();
}
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterOutlet } from '@angular/router';
import { HttpClient } from '@angular/common/http';

interface Item {
  id: number;
  name: string;
  price: number;
}

interface InvoiceItem {
  itemId: number | null;
  quantity: number;
  unitPrice: number;
  amount: number;
   
}

@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet,
    FormsModule,
    CommonModule
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  // =========================
  // BACKEND API
  // =========================

private itemApiUrl = 'https://localhost:7209/api/item';
  // =========================
  // AVAILABLE ITEMS
  // =========================
 savedInvoiceId: number | null = null;

 successMessage = '';
 errorMessage = '';
 isInvoiceSaved = false;
 availableItems: Item[] = [];

  // =========================
  // INVOICE INFORMATION
  // =========================

  invoiceNumber = '';

  invoiceDate: string = this.getTodayDate();



  // =========================
  // CUSTOMER INFORMATION
  // =========================

  customerName = '';
  whatsapp = '';
  address = '';

  // =========================
  // INVOICE ITEMS
  // =========================

  items: InvoiceItem[] = [
    {
      itemId: null,
      quantity: 1,
      unitPrice: 0,
      amount: 0
    }
  ];

  // =========================
  // SUMMARY
  // =========================

  grossAmount = 0;
  discount = 0;
  netAmount = 0;

  // =========================
  // CURRENT DATE
  // =========================

  private getTodayDate(): string {

    const today = new Date();

    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  // =========================
  // LOAD ITEMS FROM BACKEND
  // =========================

  constructor(private http: HttpClient, private cdr: ChangeDetectorRef
) {}

  ngOnInit(): void {
    this.loadItems();
    this.loadNextInvoiceNumber();
  }

  loadItems(): void {
    console.log('Calling Item API:', this.itemApiUrl);
    this.http.get<Item[]>(this.itemApiUrl).subscribe({
      next: (data) => {
        console.log('ITEM API RESPONSE', data);
        console.log('NUMBER OF ITEMS', data.length);
        console.log('FIRST ITEM:', data[0]);
        this.availableItems = data;
        this.cdr.detectChanges();
        
      },

      error: (error) => {
        console.error('Failed to load items:', error);
      }
    });
  }
  loadNextInvoiceNumber(): void{
    this.http.get(
      'https://localhost:7209/api/Invoice/next-number',{
        responseType: 'text'
      }
    ).subscribe({
      next: (number) =>{
        console.log('NEXT INVOICE NNUMBER:', number);
        this.invoiceNumber = number;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error(
          'Failed to load next invoice number:', error
        );
      }
    });
  }
  // =========================
  // ITEM SELECTED
  // =========================

  onItemSelected(invoiceItem: InvoiceItem): void {

    if (invoiceItem.itemId === null) {
      invoiceItem.unitPrice = 0;
      invoiceItem.amount = 0;

      this.calculateTotals();
      return;
    }

    const selectedItem = this.availableItems.find(
      item => item.id === invoiceItem.itemId
    );

    if (!selectedItem) {
      return;
    }

    // Automatically get price from database
    invoiceItem.unitPrice = selectedItem.price;

    // Calculate amount
    invoiceItem.amount =
      invoiceItem.quantity * invoiceItem.unitPrice;

    this.calculateTotals();
  }

  // =========================
  // ADD ITEM ROW
  // =========================

  addItem(): void {

    this.items.push({
      itemId: null,
      quantity: 1,
      unitPrice: 0,
      amount: 0
    });
  }

  // =========================
  // REMOVE ITEM ROW
  // =========================

  removeItem(index: number): void {

    if (this.items.length === 1) {
      return;
    }

    this.items.splice(index, 1);

    this.calculateTotals();
  }

  // =========================
  // CALCULATE ITEM AMOUNT
  // =========================

  calculateItemAmount(item: InvoiceItem): void {

    if (item.quantity < 1) {
      item.quantity = 1;
    }

    if (item.unitPrice < 0) {
      item.unitPrice = 0;
    }

    item.amount =
      item.quantity * item.unitPrice;

    this.calculateTotals();
  }

  // =========================
  // CALCULATE INVOICE TOTALS
  // =========================

  calculateTotals(): void {

    this.grossAmount = this.items.reduce(
      (total, item) => total + item.amount,
      0
    );

    if (this.discount < 0) {
      this.discount = 0;
    }

    if (this.discount > 100) {
      this.discount = 100;
    }

    const discountAmount =
      this.grossAmount * this.discount / 100;

    this.netAmount =
      this.grossAmount - discountAmount;
  }

  // =========================
  // DISCOUNT CHANGE
  // =========================

  onDiscountChange(): void {

    if (this.discount < 0) {
      this.discount = 0;
    }

    if (this.discount > 100) {
      this.discount = 100;
    }

    this.calculateTotals();
  }

  // =========================
  // CLEAR FORM
  // =========================

  clearForm(): void {
    this.successMessage= '';
    this.errorMessage= '';
    this.invoiceDate = this.getTodayDate();

    this.customerName = '';
    this.whatsapp = '';
    this.address = '';

    this.items = [
      {
        itemId: null,
        quantity: 1,
        unitPrice: 0,
        amount: 0
      }
    ];

    this.grossAmount = 0;
    this.discount = 0;
    this.netAmount = 0;

    this.savedInvoiceId = null;
    this.isInvoiceSaved = false;  

    this.loadNextInvoiceNumber();
  }

  // =========================
  // SAVE INVOICE
  // =========================

  saveInvoice(): void {

    this.successMessage = '';
    this.errorMessage = '';

    if(this.isInvoiceSaved){
      return;
    }

   const invoiceData = {
    invoiceDate: this.invoiceDate,
    customerName: this.customerName,
    whatsapp: this.whatsapp,
    address: this.address,
    discount: this.discount,

    items: this.items.map(item => ({
      itemId: item.itemId,
      quantity: item.quantity,
      unitPrice: item.unitPrice
    }))
   };

   console.log('Sending invoice to backend:', invoiceData);

   this.http.post(
    'https://localhost:7209/api/Invoice',
    invoiceData
   ).subscribe({
    next: (response: any) =>{
      console.log('Invoice saved successfully:', response);
      this.savedInvoiceId = response.id;
      this.invoiceNumber =response.invoiceNumber;
      this.isInvoiceSaved = true;
      this.successMessage = 'Invoice saved successfully!';
      setTimeout(() => {
        this.successMessage = '';
        this.cdr.detectChanges();
      }, 4000);
      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Failed to save Invoice:', error);
      this.errorMessage = 'Failed to save invoice. Please try again.';
      setTimeout(()=>{
        this.errorMessage = '';
        this.cdr.detectChanges();
      }, 4000);
      this.cdr.detectChanges();
    }
   });
  }

  // =========================
  // GENERATE PDF
  // =========================

  generatePdf(): void {
        this.errorMessage = '';

      if(!this.savedInvoiceId){
        this.errorMessage='Please save the invoice first.';
         setTimeout(()=>{
        this.errorMessage = '';
        this.cdr.detectChanges();
      }, 4000);
            return;
      }
      const pdfUrl =
      `https://localhost:7209/api/Invoice/${this.savedInvoiceId}/pdf`;
      window.open(pdfUrl, '_blank');
  }
}
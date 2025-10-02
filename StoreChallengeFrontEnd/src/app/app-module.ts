import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Home } from './pages/home/home';
import { Navbar } from './_components/navbar/navbar';
import { Footer } from './_components/footer/footer';
import { Baseui } from './_components/baseui/baseui';
import { Orders } from './pages/orders/orders';
import { Customers } from './pages/customers/customers';
import { Products } from './pages/products/products';
import { ReactiveFormsModule } from '@angular/forms';
import { provideHttpClient } from '@angular/common/http';

@NgModule({
  declarations: [
    App,
    Home,
    Navbar,
    Footer,
    Baseui,
    Orders,
    Customers,
    Products
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    ReactiveFormsModule,
    FormsModule
  ],
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideHttpClient()
  ],
  bootstrap: [App]
})
export class AppModule { }

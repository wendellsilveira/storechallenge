import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { Orders } from './pages/orders/orders';
import { Customers } from './pages/customers/customers';
import { Products } from './pages/products/products';

const routes: Routes = [
  { path: '', component: Home },
  { path: 'orders/list', component: Orders },
  { path: 'customers/list', component: Customers },
  { path: 'products/list', component: Products },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }

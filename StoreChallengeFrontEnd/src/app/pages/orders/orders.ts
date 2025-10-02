import { Component, OnInit } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { OrderDTO } from '../../_models/orderDTO';
import { OrderItemDTO } from '../../_models/orderItemDTO';
import { ProductDTO } from '../../_models/productDTO';

@Component({
  selector: 'app-orders',
  standalone: false,
  templateUrl: './orders.html',
  styleUrls: ['./orders.css']
})
export class Orders implements OnInit {
  baseUrl = environment.storeChallengeApiUrl;;
  orders: OrderDTO[] = [];
  products: ProductDTO[] = [];

  expandedOrderId: number | null = null;
  selectedOrder: OrderDTO | null = null;

  isEditing = false;
  formOrder: OrderDTO = this.createEmptyOrder();

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.loadOrders();
    this.loadProducts();
  }

  loadOrders() {
    this.http.get<OrderDTO[]>(`${this.baseUrl}/Order`).subscribe({
      next: data => this.orders = data ?? [],
      error: err => console.error('Erro ao carregar orders', err)
    });
  }

  loadProducts() {
    this.http.get<ProductDTO[]>(`${this.baseUrl}/Product`).subscribe({
      next: data => this.products = data ?? [],
      error: err => console.error('Erro ao carregar products', err)
    });
  }

  createEmptyOrder(): OrderDTO {
    return {
      id: 0,
      customerId: 1, //FIXO CONFORME OBSERVAÇÃO(Customer pode ser sempre fixo, consideremos que todos os pedidos serão feitos apenas por um cliente;)
      orderDate: (new Date()).toISOString(),
      customerName: '',
      totalAmount: 0,
      status: 'Pending',
      itens: []
    };
  }

  toggleExpand(orderId: number) {
    this.expandedOrderId = this.expandedOrderId === orderId ? null : orderId;
  }

  // abre o modal (o botão já tem data-bs-toggle/data-bs-target)
  openForm(order?: OrderDTO) {
    if (order) {
      this.isEditing = true;
      // clone profundo para evitar editar referência da lista
      this.formOrder = JSON.parse(JSON.stringify(order));
      // garante campos numéricos corretos e recalcula totais
      this.formOrder.itens.forEach(it => {
        it.productId = it.productId ?? null;
        it.quantity = it.quantity ?? 1;
        it.unitPrice = it.unitPrice ?? 0;
        it.totalPrice = it.totalPrice ?? (it.quantity * it.unitPrice);
      });
      this.updateTotal();
    } else {
      this.isEditing = false;
      this.formOrder = this.createEmptyOrder();
      // opcional: já adicionar um item vazio
      // this.addItem();
    }
  }

  addItem() {
    this.formOrder.itens.push({
      productId: null,
      quantity: 1,
      unitPrice: 0,
      totalPrice: 0
    });
  }

  removeItem(index: number) {
    this.formOrder.itens.splice(index, 1);
    this.updateTotal();
  }

  onProductChange(item: OrderItemDTO) {
    const p = this.products.find(x => x.id === item.productId);
    if (p) {
      item.productName = p.name;
      item.unitPrice = p.price;
      item.totalPrice = item.quantity * item.unitPrice;
    } else {
      item.productName = undefined;
      item.unitPrice = 0;
      item.totalPrice = 0;
    }
    this.updateTotal();
  }

  updateItemTotal(item: OrderItemDTO) {
    item.totalPrice = (item.quantity || 0) * (item.unitPrice || 0);
    this.updateTotal();
  }

  updateTotal() {
    this.formOrder.totalAmount = this.formOrder.itens.reduce((s, it) => s + (it.totalPrice || 0), 0);
  }

  saveOrder() {
    // regra de negócio: precisa ter pelo menos 1 produto
    if (!this.formOrder.itens || this.formOrder.itens.length === 0) {
      alert('A order precisa ter ao menos 1 produto.');
      return;
    }

    // opcional: validar quantidades >= 1
    const invalidQty = this.formOrder.itens.some(i => !i.productId || (i.quantity ?? 0) <= 0);
    if (invalidQty) {
      alert('Verifique se todos os itens têm produto selecionado e quantidade válida (>=1).');
      return;
    }

    // recalcula total antes de enviar
    this.updateTotal();

    if (this.isEditing && this.formOrder.id) {
      this.http.put(`${this.baseUrl}/Order/${this.formOrder.id}`, this.formOrder).subscribe({
        next: () => {
          this.loadOrders();
          // fecha modal manualmente se quiser (ver nota abaixo)
          this.formOrder = this.createEmptyOrder();
        },
        error: err => console.error('Erro ao alterar order', err)
      });
    } else {
      this.http.post(`${this.baseUrl}/Order`, this.formOrder).subscribe({
        next: () => {
          this.loadOrders();
          this.formOrder = this.createEmptyOrder();
        },
        error: err => console.error('Erro ao criar order', err)
      });
    }
  }

  deleteOrder(orderId: number) {
    if (!confirm(`Confirma exclusão do pedido ${orderId}?`)) return;
    this.http.delete(`${this.baseUrl}/Order/${orderId}`).subscribe({
      next: () => this.loadOrders(),
      error: err => console.error('Erro ao excluir', err)
    });
  }

  detailOrder(orderId: number) {
    this.http.get<OrderDTO>(`${this.baseUrl}/Order/${orderId}`).subscribe({
      next: data => this.selectedOrder = data,
      error: err => console.error('Erro ao buscar detalhe', err)
    });
  }
}

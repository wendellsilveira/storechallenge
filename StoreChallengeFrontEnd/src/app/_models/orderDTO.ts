import { OrderItemDTO } from "./orderItemDTO";

export interface OrderDTO {
  id?: number;
  customerId?: number;
  customerName: string;
  orderDate?: string;
  totalAmount: number;
  status: string;
  itens: OrderItemDTO[];
}

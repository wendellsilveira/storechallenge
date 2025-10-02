export interface OrderItemDTO {
  id?: number;
  productId: number | null;
  productName?: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
}

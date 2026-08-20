export interface IServiceRequest {
  id: number;
  title: string;
  description: string;
  categoryId: number;
  priority: string;
  status: string;
  createdById: number;
  assingedToId: number | null; // Nullable if no technician is assigned yet
  createdDate: string | Date;
}
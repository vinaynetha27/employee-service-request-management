export interface IServiceRequestDto {
  id: number;
  title: string;
  description: string;
  priority: string;
  status: string;
  categoryName: string;
  createdBy: string;
  createdDate: string | Date; // Can be read as a string ISO timestamp or parsed Date object
  assingedTo: string | null;  // Keeps the exact backend typo 'assingedTo' and allows nulls
   categoryId: 0,
    createdById: 0,
    assingedToId: 0,
}
export interface ApiResponse<T> {
  success: boolean;
  data: T | null;
  error: ApiError | null;
  pagination: PaginationMeta | null;
  traceId: string;
  timestamp: string;
}

export interface ApiError {
  code: string;
  message: string;
  validationErrors: Record<string, string[]> | null;
}

export interface PaginationMeta {
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

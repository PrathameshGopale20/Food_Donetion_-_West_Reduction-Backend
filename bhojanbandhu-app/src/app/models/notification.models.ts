export interface NotificationItem {
  id: number;
  message: string;
  isRead: boolean;
  createdAtUtc: string;
  type?: string | null;
  relatedEntityId?: number | null;
}

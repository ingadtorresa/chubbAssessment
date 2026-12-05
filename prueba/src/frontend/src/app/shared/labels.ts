import { BusinessType } from '../core/api/models';

export const BUSINESS_TYPE_LABELS: Readonly<Record<BusinessType, string>> = {
  Office: 'Office',
  RetailShop: 'Retail shop',
  Restaurant: 'Restaurant',
  Workshop: 'Workshop',
};

export function businessTypeLabel(code: string): string {
  return BUSINESS_TYPE_LABELS[code as BusinessType] ?? code;
}

import { reactive } from 'vue'
import { toast } from 'vue3-toastify'
import type { BillData, BillLine } from '@/components/Bills/POSDialog.vue'
import { toLocalDateTimeInput } from '@/components/shared/dateTime'
import { useEntityForm } from './useEntityForm'

export type BillDetails = Omit<BillData, 'billItems'> & {
  id: string
  billNumber: number
  createdUserName?: string | null
  accountTree: { accountName: string; accountCode: string }
  currency: { currencyName: string; currencySymbol: string }
  billItems: (BillLine & { id: string; item: { barcode: string } })[]
  totalAmount: number
}

export function useBillForm() {
  const form = reactive(useEntityForm<BillData>('/api/bills', () => ({
    billNumber: undefined,
    billType: '',
    accountTreeGuid: null,
    currencyGuid: null,
    currencyEqualValue: 1,
    date: toLocalDateTimeInput(new Date()),
    billItems: [],
    notes: '',
  })))

  function openEdit(data: BillDetails, expectedId: unknown = data?.id) {
    if (form.formOpen || form.deleteOpen) return
    if (!data?.id || data.id !== expectedId || !Array.isArray(data.billItems) ||
        data.billItems.some(line => !line.id || !line.itemGuid || !line.item?.name)) {
      toast.error('بيانات الفاتورة غير مكتملة. تعذّر فتح التعديل.')
      return
    }

    form.edit({
      id: data.id,
      billNumber: data.billNumber,
      billType: data.billType,
      accountTreeGuid: data.accountTreeGuid,
      currencyGuid: data.currencyGuid,
      date: data.date.slice(0, 16),
      notes: data.notes ?? '',
      currencyEqualValue: Number(data.currencyEqualValue ?? 1),
      billItems: data.billItems.map(({ id, itemGuid, item, qty, price, notes }) =>
        ({ id, itemGuid, item: { name: item.name }, qty, price, notes: notes ?? '' })
      ),
    })
  }

  return { form, openEdit }
}

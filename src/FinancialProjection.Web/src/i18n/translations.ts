export type Lang = 'th' | 'en'

export type TranslationKey =
  // Tabs
  | 'tab.income' | 'tab.expenses' | 'tab.assets' | 'tab.debts'
  // SubCategories
  | 'subcat.fixed' | 'subcat.variable' | 'subcat.investment' | 'subcat.saving' | 'subcat.all'
  // Income-specific subcategory labels
  | 'income.subcat.fixed' | 'income.subcat.variable'
  // Pages
  | 'page.dataentry' | 'page.dashboard' | 'page.projection'
  // Months full
  | 'month.1' | 'month.2' | 'month.3' | 'month.4' | 'month.5' | 'month.6'
  | 'month.7' | 'month.8' | 'month.9' | 'month.10' | 'month.11' | 'month.12'
  // Months short
  | 'month.s.1' | 'month.s.2' | 'month.s.3' | 'month.s.4' | 'month.s.5' | 'month.s.6'
  | 'month.s.7' | 'month.s.8' | 'month.s.9' | 'month.s.10' | 'month.s.11' | 'month.s.12'
  // Actions
  | 'action.add' | 'action.delete' | 'action.logout' | 'action.save'
  | 'action.copyYear' | 'action.cancel' | 'action.confirm' | 'action.replace' | 'action.merge'
  // Labels
  | 'label.newItem' | 'label.monthTotal' | 'label.yearTotal'
  | 'label.allMonths' | 'label.noData' | 'label.subcategory'
  | 'label.trendTitle' | 'label.year' | 'label.month'
  // Messages
  | 'msg.addError' | 'msg.copySuccess' | 'msg.deleteConfirm'
  | 'msg.copyConflict' | 'msg.copying'
  // Dashboard
  | 'dash.netWorth' | 'dash.survivalRatio' | 'dash.debtToAsset'
  | 'dash.fixedExpense' | 'dash.variableExpense' | 'dash.investment' | 'dash.savings'
  | 'dash.trendIncome' | 'dash.trendExpenses' | 'dash.trendNet'
  // Copy dialog
  | 'copy.title' | 'copy.body' | 'copy.conflictBody' | 'copy.errorBody'
  | 'copy.doneBody'

type Translations = Record<Lang, Record<TranslationKey, string>>

export const translations: Translations = {
  th: {
    'tab.income':   'รายรับ',
    'tab.expenses': 'รายจ่าย',
    'tab.assets':   'สินทรัพย์',
    'tab.debts':    'หนี้สิน',

    'subcat.fixed':      'ประจำ',
    'subcat.variable':   'ผันแปร',
    'subcat.investment': 'ลงทุน',
    'subcat.saving':     'ออม',
    'subcat.all':        'ทั้งหมด',

    'income.subcat.fixed':    'ทางตรง',
    'income.subcat.variable': 'ทางอ้อม',

    'page.dataentry':  'บันทึกข้อมูล',
    'page.dashboard':  'แดชบอร์ด',
    'page.projection': 'คาดการณ์',

    'month.1':  'มกราคม',   'month.2':  'กุมภาพันธ์', 'month.3':  'มีนาคม',
    'month.4':  'เมษายน',   'month.5':  'พฤษภาคม',   'month.6':  'มิถุนายน',
    'month.7':  'กรกฎาคม',  'month.8':  'สิงหาคม',   'month.9':  'กันยายน',
    'month.10': 'ตุลาคม',   'month.11': 'พฤศจิกายน', 'month.12': 'ธันวาคม',

    'month.s.1':  'ม.ค.',  'month.s.2':  'ก.พ.',  'month.s.3':  'มี.ค.',
    'month.s.4':  'เม.ย.', 'month.s.5':  'พ.ค.',  'month.s.6':  'มิ.ย.',
    'month.s.7':  'ก.ค.',  'month.s.8':  'ส.ค.',  'month.s.9':  'ก.ย.',
    'month.s.10': 'ต.ค.',  'month.s.11': 'พ.ย.',  'month.s.12': 'ธ.ค.',

    'action.add':     '+ เพิ่มรายการ',
    'action.delete':  'ลบ',
    'action.logout':  'ออกจากระบบ',
    'action.save':    'บันทึก',
    'action.copyYear':  'คัดลอกไปปี',
    'action.cancel':  'ยกเลิก',
    'action.confirm': 'ยืนยัน',
    'action.replace': 'แทนที่',
    'action.merge':   'รวม',

    'label.newItem':    'ชื่อรายการใหม่...',
    'label.monthTotal': 'รวมเดือนนี้',
    'label.yearTotal':  'รวมทั้งปี',
    'label.allMonths':  'ทุกเดือน',
    'label.noData':     'ยังไม่มีข้อมูล',
    'label.subcategory':'หมวดย่อย',
    'label.trendTitle': 'ภาพรวมรายปี',
    'label.year':       'ปี',
    'label.month':      'เดือน',

    'msg.addError':      'ไม่สามารถเพิ่มรายการได้',
    'msg.copySuccess':   'คัดลอกสำเร็จ',
    'msg.deleteConfirm': 'ลบ "$name" ออกจากรายการ?',
    'msg.copyConflict':  'มีรายการอยู่แล้ว',
    'msg.copying':       'กำลังคัดลอก...',

    'dash.netWorth':          'มูลค่าสุทธิ',
    'dash.survivalRatio':     'อัตราการอยู่รอด',
    'dash.debtToAsset':       'หนี้ต่อทรัพย์สิน',
    'dash.fixedExpense':      'รายจ่ายประจำ',
    'dash.variableExpense':   'รายจ่ายผันแปร',
    'dash.investment':        'การลงทุน',
    'dash.savings':           'การออม',
    'dash.trendIncome':       'รายรับ',
    'dash.trendExpenses':     'รายจ่าย',
    'dash.trendNet':          'ยอดสุทธิ',

    'copy.title':       'คัดลอกไปปีถัดไป',
    'copy.body':        'คัดลอกรายการจากปี $from ไปปี $to',
    'copy.conflictBody':'ปี $to มีรายการอยู่แล้ว $count รายการ — ต้องการ แทนที่ หรือ รวม?',
    'copy.errorBody':   'เกิดข้อผิดพลาด กรุณาลองใหม่',
    'copy.doneBody':    'คัดลอกสำเร็จ $count รายการ',
  },

  en: {
    'tab.income':   'Income',
    'tab.expenses': 'Expenses',
    'tab.assets':   'Assets',
    'tab.debts':    'Debts',

    'subcat.fixed':      'Fixed',
    'subcat.variable':   'Variable',
    'subcat.investment': 'Investment',
    'subcat.saving':     'Saving',
    'subcat.all':        'All',

    'income.subcat.fixed':    'Active',
    'income.subcat.variable': 'Passive',

    'page.dataentry':  'Data Entry',
    'page.dashboard':  'Dashboard',
    'page.projection': 'Projection',

    'month.1':  'January',   'month.2':  'February',  'month.3':  'March',
    'month.4':  'April',     'month.5':  'May',        'month.6':  'June',
    'month.7':  'July',      'month.8':  'August',     'month.9':  'September',
    'month.10': 'October',   'month.11': 'November',   'month.12': 'December',

    'month.s.1':  'Jan', 'month.s.2':  'Feb', 'month.s.3':  'Mar',
    'month.s.4':  'Apr', 'month.s.5':  'May', 'month.s.6':  'Jun',
    'month.s.7':  'Jul', 'month.s.8':  'Aug', 'month.s.9':  'Sep',
    'month.s.10': 'Oct', 'month.s.11': 'Nov', 'month.s.12': 'Dec',

    'action.add':       '+ Add Item',
    'action.delete':    'Delete',
    'action.logout':    'Log Out',
    'action.save':      'Save',
    'action.copyYear':  'Copy to Year',
    'action.cancel':    'Cancel',
    'action.confirm':   'Confirm',
    'action.replace':   'Replace',
    'action.merge':     'Merge',

    'label.newItem':    'New item name...',
    'label.monthTotal': 'Month Total',
    'label.yearTotal':  'Year Total',
    'label.allMonths':  'All Months',
    'label.noData':     'No data yet',
    'label.subcategory':'Subcategory',
    'label.trendTitle': 'Year Overview',
    'label.year':       'Year',
    'label.month':      'Month',

    'msg.addError':      'Failed to add item',
    'msg.copySuccess':   'Copied successfully',
    'msg.deleteConfirm': 'Remove "$name" from the list?',
    'msg.copyConflict':  'Items already exist',
    'msg.copying':       'Copying...',

    'dash.netWorth':          'Net Worth',
    'dash.survivalRatio':     'Survival Ratio',
    'dash.debtToAsset':       'Debt to Asset',
    'dash.fixedExpense':      'Fixed Expenses',
    'dash.variableExpense':   'Variable Expenses',
    'dash.investment':        'Investment Ratio',
    'dash.savings':           'Savings Ratio',
    'dash.trendIncome':       'Income',
    'dash.trendExpenses':     'Expenses',
    'dash.trendNet':          'Net',

    'copy.title':       'Copy to Next Year',
    'copy.body':        'Copy items from $from to $to',
    'copy.conflictBody':'Year $to already has $count items — Replace or Merge?',
    'copy.errorBody':   'An error occurred. Please try again.',
    'copy.doneBody':    'Copied $count items successfully',
  },
}

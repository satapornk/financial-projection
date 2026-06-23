import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import { translations, type Lang, type TranslationKey } from '../i18n/translations'

interface LocaleStore {
  lang: Lang
  setLang: (lang: Lang) => void
  t: (key: TranslationKey, vars?: Record<string, string | number>) => string
}

export const useLocale = create<LocaleStore>()(
  persist(
    (set, get) => ({
      lang: 'th',
      setLang: (lang) => set({ lang }),
      t: (key, vars) => {
        const str = translations[get().lang][key] ?? key
        if (!vars) return str
        return Object.entries(vars).reduce(
          (s, [k, v]) => s.replace(`$${k}`, String(v)),
          str,
        )
      },
    }),
    { name: 'fp-locale' },
  ),
)

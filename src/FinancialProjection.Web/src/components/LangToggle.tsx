import { useLocale } from '../stores/useLocale'

export function LangToggle() {
  const { lang, setLang } = useLocale()
  return (
    <div className="lang-toggle" role="group" aria-label="Language">
      <button
        type="button"
        className={`lang-btn${lang === 'th' ? ' active' : ''}`}
        onClick={() => setLang('th')}
      >
        TH
      </button>
      <button
        type="button"
        className={`lang-btn${lang === 'en' ? ' active' : ''}`}
        onClick={() => setLang('en')}
      >
        EN
      </button>
    </div>
  )
}

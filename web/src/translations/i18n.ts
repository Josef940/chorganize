import i18n from 'i18next'
import LanguageDetector from 'i18next-browser-languagedetector'
import { initReactI18next } from 'react-i18next'
import { danish } from './danish.ts'
import { english } from './english.ts'

export const languages = [
  { code: 'en', name: 'English' },
  { code: 'da', name: 'Dansk' },
]

// Lets TypeScript check that every text we use exists.
declare module 'i18next' {
  interface CustomTypeOptions {
    resources: { translation: typeof english }
  }
}

// Screen readers and the browser's own translation need to know the language of the page.
i18n.on('languageChanged', () => {
  document.documentElement.lang = i18n.resolvedLanguage ?? 'en'
})

void i18n
  .use(LanguageDetector)
  .use(initReactI18next)
  .init({
    resources: {
      en: { translation: english },
      da: { translation: danish },
    },
    supportedLngs: languages.map((language) => language.code),
    fallbackLng: 'en',
    // The language the user chose comes first, and then the language of the browser.
    detection: { order: ['localStorage', 'navigator'], lookupLocalStorage: 'chorganize-language' },
    // React already protects against HTML in the texts.
    interpolation: { escapeValue: false },
  })

export { i18n }

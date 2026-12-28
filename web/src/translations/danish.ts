import type { Translation } from './english.ts'

export const danish: Translation = {
  loading: 'Indlæser',
  error: {
    message: 'Noget gik galt. Prøv igen.',
    tryAgain: 'Prøv igen',
  },
  topBar: {
    logOut: 'Log ud',
    switchToDarkMode: 'Skift til mørk tilstand',
    switchToLightMode: 'Skift til lys tilstand',
    chooseLanguage: 'Vælg sprog',
  },
  frontPage: {
    title: 'Hvornår skiftede du sidst sengetøj?',
    description: 'Chorganize holder styr på de pligter, der er lette at glemme, og viser dig, hvornår det er tid igen.',
    continueWithGoogle: 'Fortsæt med Google',
    exampleChores: {
      label: 'Eksempler på pligter',
      bedsheets: { name: 'Skift sengetøj', interval: 'Hver 3. uge', due: '2 dage over tid' },
      plants: { name: 'Vand planterne', interval: 'Hver 5. dag', due: 'I dag' },
      oven: { name: 'Rengør ovnen', interval: 'Hver 2. måned', due: 'Om 12 dage' },
    },
  },
  homePage: {
    welcome: 'Velkommen, {{name}}',
    noChoresYet: 'Dine pligter bliver vist her.',
  },
}

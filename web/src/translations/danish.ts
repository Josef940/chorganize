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
      bedsheets: 'Skift sengetøj',
      plants: 'Vand planterne',
      oven: 'Rengør ovnen',
    },
  },
  chores: {
    title: 'Dine pligter',
    empty: 'Du har ingen pligter endnu.',
    intervalDays_one: 'Hver dag',
    intervalDays_other: 'Hver {{count}}. dag',
    intervalWeeks_one: 'Hver uge',
    intervalWeeks_other: 'Hver {{count}}. uge',
    intervalMonths_one: 'Hver måned',
    intervalMonths_other: 'Hver {{count}}. måned',
    neverCompleted: 'Ikke gjort endnu',
    overdue_one: '{{count}} dag over tid',
    overdue_other: '{{count}} dage over tid',
    dueToday: 'I dag',
    dueIn_one: 'I morgen',
    dueIn_other: 'Om {{count}} dage',
    done: 'Færdig',
    markAsDone: 'Færdig: {{name}}',
    doneToday: 'Gjort i dag',
    markAsDoneFailed: 'Pligten blev ikke markeret som færdig. Prøv igen.',
  },
}

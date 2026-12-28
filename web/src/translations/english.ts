export const english = {
  loading: 'Loading',
  error: {
    message: 'Something went wrong. Please try again.',
    tryAgain: 'Try again',
  },
  topBar: {
    logOut: 'Log out',
    switchToDarkMode: 'Switch to dark mode',
    switchToLightMode: 'Switch to light mode',
    chooseLanguage: 'Choose language',
  },
  frontPage: {
    title: 'When did you last change the sheets?',
    description: 'Chorganize keeps track of the chores that are easy to forget, and shows you which ones are due.',
    continueWithGoogle: 'Continue with Google',
    exampleChores: {
      label: 'Example chores',
      bedsheets: { name: 'Change the bedsheets', interval: 'Every 3 weeks', due: '2 days overdue' },
      plants: { name: 'Water the plants', interval: 'Every 5 days', due: 'Today' },
      oven: { name: 'Clean the oven', interval: 'Every 2 months', due: 'In 12 days' },
    },
  },
  homePage: {
    welcome: 'Welcome, {{name}}',
    noChoresYet: 'Your chores will be shown here.',
  },
}

/** Every language must have the same texts as English, otherwise the build fails. */
export type Translation = typeof english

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
      bedsheets: 'Change the bedsheets',
      plants: 'Water the plants',
      oven: 'Clean the oven',
    },
  },
  chores: {
    title: 'Your chores',
    empty: "You don't have any chores yet.",
    intervalDays_one: 'Every day',
    intervalDays_other: 'Every {{count}} days',
    intervalWeeks_one: 'Every week',
    intervalWeeks_other: 'Every {{count}} weeks',
    intervalMonths_one: 'Every month',
    intervalMonths_other: 'Every {{count}} months',
    neverCompleted: 'Not done yet',
    overdue_one: '{{count}} day overdue',
    overdue_other: '{{count}} days overdue',
    dueToday: 'Today',
    dueIn_one: 'Tomorrow',
    dueIn_other: 'In {{count}} days',
    done: 'Done',
    markAsDone: 'Done: {{name}}',
    doneToday: 'Done today',
    markAsDoneFailed: 'The chore was not marked as done. Please try again.',
  },
}

/** Every language must have the same texts as English, otherwise the build fails. */
export type Translation = typeof english

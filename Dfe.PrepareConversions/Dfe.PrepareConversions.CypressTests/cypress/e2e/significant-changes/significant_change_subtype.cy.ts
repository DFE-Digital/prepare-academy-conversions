/// <reference types="cypress" />
import significantChangeSubtype from '../../pages/significantChangeSubtype';
import { Logger } from '../../support/logger';

describe('Significant change - select subtype', () => {
    beforeEach(() => {
        cy.login();
        Logger.log('Visit the homepage before each test');
        cy.visit('/');
        cy.acceptCookies();
    });

    const openTaskList = (then: () => void) => {
        cy.visit('/significant-change/project-list');

        cy.getByDataCy('select-projectlist-filter-count')
            .invoke('text')
            .then((countText) => {
                const match = countText.match(/\d+/);
                const count = match ? parseInt(match[0], 10) : 0;

                if (count === 0) {
                    Logger.log('No significant change projects available - skipping');
                    cy.contains('There are no matching results.').should('be.visible');
                    return;
                }

                cy.getById('school-name-0').click();
                cy.url().should('match', /\/significant-change\/task-list\/\d+(\?.*)?$/);

                then();
            });
    };

    it('Should show the subtype line in the project header above Project owner', () => {
        openTaskList(() => {
            significantChangeSubtype.verifyHeaderLinkVisible().verifyHeaderLinkAboveProjectOwner();
        });
    });

    it('Should open the Select subtype page from the header and show every option', () => {
        openTaskList(() => {
            significantChangeSubtype.openFromHeader();

            significantChangeSubtype.verifyPageLoaded().verifyAllOptionsVisible();
        });
    });

    it('Should require a subtype to be selected on save', () => {
        openTaskList(() => {
            significantChangeSubtype.openFromHeader();
            // A previously saved subtype would pre-select an option, so only assert the error when none is set
            cy.get('.govuk-radios__input:checked').then(($checked) => {
                if ($checked.length > 0) {
                    Logger.log('A subtype is already saved - skipping empty-save validation');
                    return;
                }

                significantChangeSubtype.save();

                significantChangeSubtype
                    .verifyErrorSummaryContains('Select a subtype')
                    .verifyInlineError('Select a subtype');
                cy.url().should('match', /\/significant-change\/task-list\/\d+\/subtype$/);
            });
        });
    });

    it('Should save the selected subtype, return to the task list and show it in the header', () => {
        openTaskList(() => {
            significantChangeSubtype.openFromHeader();

            significantChangeSubtype.selectOption('Adding a satellite site').save();

            cy.url().should('match', /\/significant-change\/task-list\/\d+(\?.*)?$/);
            cy.getByDataTest('subtype-summary').should('contain.text', 'Adding a satellite site');

            significantChangeSubtype.openFromHeader();
            significantChangeSubtype.verifyOptionSelected('Adding a satellite site');
        });
    });
});

/// <reference types="cypress" />
import significantChangeSpecialistBaseConsiderations from '../../pages/significantChangeSpecialistBaseConsiderations';
import { Logger } from '../../support/logger';
import { invalidSharePointLinks, verifySharePointLinkValidation } from 'cypress/support/sharePointLinkValidation';

describe('Significant change - specialist base considerations', () => {
    const taskName = 'Specialist base considerations';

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

    it('Should show all fields', () => {
        openTaskList(() => {
            significantChangeSpecialistBaseConsiderations.openTask(taskName);

            significantChangeSpecialistBaseConsiderations
                .verifyPageLoaded()
                .verifyAllOptionsPresent(['answer-yes', 'answer-no', 'not-applicable'])
                .verifySupportingEvidencePresent();
        });
    });

    it('Should show the task and require additional information when No is selected', () => {
        openTaskList(() => {
            significantChangeSpecialistBaseConsiderations.openTask(taskName);

            significantChangeSpecialistBaseConsiderations
                .selectNo()
                .enterAdditionalInformation(' ')
                .clickSaveButton()
                .verifyErrorSummaryContains('Enter details')
                .verifyInlineError('AdditionalInformation', 'Enter details');

            significantChangeSpecialistBaseConsiderations
                .selectNo()
                .enterAdditionalInformation('Specialist base requirements are being addressed')
                .enterSupportingEvidence('https://educationgovuk.sharepoint.com/sites/specialist/evidence')
                .clickSaveButton();

            cy.url().should('match', /\/significant-change\/task-list\/\d+$/);
            cy.contains('a', taskName).should('be.visible');
        });
    });

    invalidSharePointLinks.forEach(({ name, value, error }) => {
        it(`rejects ${name} as supporting evidence`, () => {
            openTaskList(() => {
                significantChangeSpecialistBaseConsiderations.openTask(taskName);
                significantChangeSpecialistBaseConsiderations.selectYes();
                verifySharePointLinkValidation('SupportingEvidence', value, error);
            });
        });
    });
});

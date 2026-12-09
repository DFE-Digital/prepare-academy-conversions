/// <reference types="cypress" />
import significantChangeAcademyPerformanceConcerns from '../../pages/significantChangeAcademyPerformanceConcerns';
import { Logger } from '../../support/logger';
import { invalidSharePointLinks, verifySharePointLinkValidation } from 'cypress/support/sharePointLinkValidation';

describe('Significant change - academy performance concerns', () => {
    const taskTitle = 'Academy performance concerns';
    const answerRequiredError =
        'Select whether there are any existing performance concerns that would make it a risk to increase SEN pupil places';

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
            significantChangeAcademyPerformanceConcerns.openTask(taskTitle);

            significantChangeAcademyPerformanceConcerns
                .verifyPageLoaded()
                .verifyAllOptionsPresent(['answer-yes', 'answer-no', 'not-applicable'])
                .verifySupportingEvidencePresent();
        });
    });

    it('Should only show the details box when Yes is selected', () => {
        openTaskList(() => {
            significantChangeAcademyPerformanceConcerns.openTask(taskTitle);

            significantChangeAcademyPerformanceConcerns
                .selectNo()
                .verifyAdditionalInformationVisible(false)
                .selectYes()
                .verifyAdditionalInformationVisible(true);
        });
    });

    it('Should require details when Yes is selected and then save', () => {
        openTaskList(() => {
            significantChangeAcademyPerformanceConcerns.openTask(taskTitle);

            significantChangeAcademyPerformanceConcerns
                .selectYes()
                .enterAdditionalInformation(' ')
                .clickSaveButton()
                .verifyErrorSummaryContains('Enter details')
                .verifyInlineError('AdditionalInformation', 'Enter details');

            significantChangeAcademyPerformanceConcerns
                .selectYes()
                .enterAdditionalInformation('Some performance concerns')
                .enterSupportingEvidence('https://educationgovuk.sharepoint.com/sites/sen/evidence')
                .clickSaveButton();

            cy.url().should('match', /\/significant-change\/task-list\/\d+$/);
            cy.contains('a', taskTitle).should('be.visible');
        });
    });

    it('Should save when No is selected without details', () => {
        openTaskList(() => {
            significantChangeAcademyPerformanceConcerns.openTask(taskTitle);

            significantChangeAcademyPerformanceConcerns.selectNo().clickSaveButton();

            cy.url().should('match', /\/significant-change\/task-list\/\d+$/);
        });
    });

    it('Should save when Not applicable is selected without details', () => {
        openTaskList(() => {
            significantChangeAcademyPerformanceConcerns.openTask(taskTitle);

            significantChangeAcademyPerformanceConcerns.selectNotApplicable().clickSaveButton();

            cy.url().should('match', /\/significant-change\/task-list\/\d+$/);
        });
    });

    invalidSharePointLinks.forEach(({ name, value, error }) => {
        it(`rejects ${name} as supporting evidence`, () => {
            openTaskList(() => {
                significantChangeAcademyPerformanceConcerns.openTask(taskTitle);
                significantChangeAcademyPerformanceConcerns.selectNo();
                verifySharePointLinkValidation('SupportingEvidence', value, error);
            });
        });
    });
});

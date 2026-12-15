/// <reference types="cypress" />
import significantChangeTaskList from '../../pages/significantChangeTaskList';
import significantChangeRecommendation from '../../pages/significantChangeRecommendation';
import { Logger } from '../../support/logger';

describe('Significant change - recommendation', () => {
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
            significantChangeTaskList.openRecommendationTask();

            significantChangeRecommendation
                .verifyPageLoaded()
                .verifyAllOptionsPresent()
                .verifyAllDetailsHidden();
        });
    });

    it('Should show Give details when an option other than approve is selected', () => {
        openTaskList(() => {
            significantChangeTaskList.openRecommendationTask();

            significantChangeRecommendation.selectApprove().verifyAllDetailsHidden();
            significantChangeRecommendation.selectApproveWithConditions().verifyDetailsVisible('approve-with-conditions');
            significantChangeRecommendation.selectWithdraw().verifyDetailsVisible('withdraw');
            significantChangeRecommendation.selectDecline().verifyDetailsVisible('decline');
            cy.contains('label', 'Give details').should('be.visible');
            cy.contains('Enter further information if required').should('not.exist');
        });
    });

    it('Should require details when an option other than approve is selected', () => {
        openTaskList(() => {
            significantChangeTaskList.openRecommendationTask();

            significantChangeRecommendation.selectWithdraw().save();

            significantChangeRecommendation
                .verifyErrorSummaryContains('Enter details')
                .verifyInlineError('WithdrawMoreInformation', 'Enter details');
        });
    });

    it('Should require and option to be selected', () => {
        openTaskList(() => {
            significantChangeTaskList.openRecommendationTask();

            significantChangeRecommendation.save();

            significantChangeRecommendation
                .verifyErrorSummaryContains('Select an option')
                .verifyInlineError('Recommendation', 'Select an option');

            cy.url().should('match', /\/significant-change\/task-list\/\d+$/);
            significantChangeTaskList.verifyRecommendationTaskVisible();
        });
    });
});
